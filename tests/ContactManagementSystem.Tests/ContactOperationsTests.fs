// ContactOperationsTests.fs
// This file tests the Services layer logic in ContactOperations: adding, updating,
// deleting, finding, listing and searching contacts (by name and by phone), including
// failure cases such as duplicate Ids, unknown Ids and invalid data.
// Every test starts from a small immutable Map, so tests are independent of each other
// and need no Windows Forms.
// Fit in the project: Member 4 runs these tests to check Member 2's work.

module ContactManagementSystem.Tests.ContactOperationsTests

open Xunit
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

// ---------- Test data ----------

let alice = Contact.create 1 "Alice Johnson" "0101234567" "alice@example.com"
let bob = Contact.create 2 "Bob Smith" "+20 100 555 1234" ""
let carol = Contact.create 3 "Carol Alison" "(02) 555-0199" "carol@example.com"

/// A contact book containing alice, bob and carol.
let seeded: Map<int, Contact> =
    [ alice; bob; carol ]
    |> List.fold
        (fun book contact ->
            match ContactOperations.addContact contact book with
            | Ok updated -> updated
            | Error error -> failwithf "Test setup failed: %A" error)
        ContactOperations.empty

let idsOf (contacts: Contact list) : int list = contacts |> List.map (fun c -> c.Id)

// ---------- Add ----------

[<Fact>]
let ``adding a contact puts it in the book`` () =
    match ContactOperations.addContact alice ContactOperations.empty with
    | Ok book -> Assert.Equal(Some alice, ContactOperations.findContact 1 book)
    | Error error -> failwithf "Unexpected error: %A" error

[<Fact>]
let ``adding does not modify the original book`` () =
    let extra = Contact.create 4 "Dan Brown" "0109876543" ""
    ContactOperations.addContact extra seeded |> ignore
    Assert.Equal(3, Map.count seeded)

[<Fact>]
let ``adding a duplicate id fails`` () =
    let clash = Contact.create 1 "Someone Else" "0109876543" ""
    let expected: Result<Map<int, Contact>, OperationError> = Error(DuplicateId 1)
    Assert.Equal(expected, ContactOperations.addContact clash seeded)

[<Fact>]
let ``adding an invalid contact fails with the validation errors`` () =
    let invalid = Contact.create 9 "" "12" ""

    match ContactOperations.addContact invalid seeded with
    | Error(InvalidContact errors) -> Assert.Equal<ValidationError list>([ EmptyName; InvalidPhone ], errors)
    | other -> failwithf "Expected InvalidContact but got %A" other

[<Fact>]
let ``nextId is 1 for an empty book and highest id plus one otherwise`` () =
    Assert.Equal(1, ContactOperations.nextId ContactOperations.empty)
    Assert.Equal(4, ContactOperations.nextId seeded)

// ---------- Update ----------

[<Fact>]
let ``updating replaces the contact with the same id`` () =
    let renamed = { alice with Name = "Alice Cooper" }

    match ContactOperations.updateContact renamed seeded with
    | Ok book ->
        Assert.Equal(Some renamed, ContactOperations.findContact 1 book)
        Assert.Equal(3, Map.count book)
    | Error error -> failwithf "Unexpected error: %A" error

[<Fact>]
let ``updating an unknown id fails`` () =
    let ghost = Contact.create 99 "Ghost Person" "0101234567" ""
    let expected: Result<Map<int, Contact>, OperationError> = Error(ContactNotFound 99)
    Assert.Equal(expected, ContactOperations.updateContact ghost seeded)

[<Fact>]
let ``updating with invalid data fails and keeps the old contact`` () =
    let broken = { alice with Email = "not-an-email" }

    match ContactOperations.updateContact broken seeded with
    | Error(InvalidContact errors) -> Assert.Equal<ValidationError list>([ InvalidEmail ], errors)
    | other -> failwithf "Expected InvalidContact but got %A" other

    Assert.Equal(Some alice, ContactOperations.findContact 1 seeded)

// ---------- Delete ----------

[<Fact>]
let ``deleting removes the contact`` () =
    match ContactOperations.deleteContact 2 seeded with
    | Ok book ->
        Assert.Equal(None, ContactOperations.findContact 2 book)
        Assert.Equal<int list>([ 1; 3 ], idsOf (ContactOperations.getAll book))
    | Error error -> failwithf "Unexpected error: %A" error

[<Fact>]
let ``deleting an unknown id fails`` () =
    let expected: Result<Map<int, Contact>, OperationError> = Error(ContactNotFound 42)
    Assert.Equal(expected, ContactOperations.deleteContact 42 seeded)

// ---------- Find and list ----------

[<Fact>]
let ``finding an existing contact returns it`` () =
    Assert.Equal(Some bob, ContactOperations.findContact 2 seeded)

[<Fact>]
let ``finding a non-existing contact returns None`` () =
    Assert.Equal(None, ContactOperations.findContact 99 seeded)

[<Fact>]
let ``getAll returns contacts ordered by id`` () =
    Assert.Equal<int list>([ 1; 2; 3 ], idsOf (ContactOperations.getAll seeded))

// ---------- Search by name ----------

[<Fact>]
let ``search by name is case-insensitive and matches part of the name`` () =
    Assert.Equal<int list>([ 1; 3 ], idsOf (ContactOperations.searchByName "ALI" seeded))

[<Fact>]
let ``search by name with an empty query returns everyone`` () =
    Assert.Equal<int list>([ 1; 2; 3 ], idsOf (ContactOperations.searchByName "  " seeded))

[<Fact>]
let ``search by name finds nothing for a non-existing name`` () =
    Assert.Empty(ContactOperations.searchByName "Zorro" seeded)

// ---------- Search by phone ----------

[<Fact>]
let ``search by phone matches part of the number`` () =
    Assert.Equal<int list>([ 2; 3 ], idsOf (ContactOperations.searchByPhone "555" seeded))

[<Fact>]
let ``search by phone ignores formatting characters`` () =
    Assert.Equal<int list>([ 3 ], idsOf (ContactOperations.searchByPhone "(02) 555" seeded))

[<Fact>]
let ``search by phone finds nothing for a non-existing number`` () =
    Assert.Empty(ContactOperations.searchByPhone "999999" seeded)

[<Fact>]
let ``search by phone with letters only finds nothing`` () =
    Assert.Empty(ContactOperations.searchByPhone "abc" seeded)

// ---------- Combined search ----------

[<Fact>]
let ``combined search must match both name and phone`` () =
    Assert.Equal<int list>([ 3 ], idsOf (ContactOperations.search "ali" "555" seeded))
    Assert.Empty(ContactOperations.search "bob" "010123" seeded)

// ---------- Error messages ----------

[<Fact>]
let ``operation errors have readable messages`` () =
    Assert.Contains("1", ContactOperations.errorMessage (DuplicateId 1))
    Assert.Contains("99", ContactOperations.errorMessage (ContactNotFound 99))
    Assert.Contains("Name is required", ContactOperations.errorMessage (InvalidContact [ EmptyName ]))
