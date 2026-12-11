
namespace ContactManagementSystem.Tests

open Xunit
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

module ContactOperationsTests =

    let private validContact id name phone email =
        Contact.create id name phone email

    [<Fact>]
    let ``add inserts a valid contact`` () =
        let contact = validContact 1 "Ali" "1234567" "ali@mail.com"
        let result = ContactOperations.add contact ContactOperations.empty

        match result with
        | Ok contacts ->
            Assert.Equal(Some contact, ContactOperations.find 1 contacts)
        | Error error ->
            failwithf "Expected contact to be added, but got %A" error

    [<Fact>]
    let ``add rejects duplicate phone even with different formatting`` () =
        let first = validContact 1 "Ali" "123-4567" ""
        let second = validContact 2 "Mona" "1234567" ""

        let contacts =
            ContactOperations.add first ContactOperations.empty
            |> Result.defaultWith (fun error -> failwithf "%A" error)

        Assert.Equal(
            Error (DuplicatePhone "1234567"),
            ContactOperations.add second contacts
        )

    [<Fact>]
    let ``update changes an existing contact`` () =
        let original = validContact 1 "Ali" "1234567" ""
        let updated = validContact 1 "Ali Hassan" "7654321" ""

        let contacts =
            ContactOperations.add original ContactOperations.empty
            |> Result.defaultWith (fun error -> failwithf "%A" error)

        let result = ContactOperations.update updated contacts

        match result with
        | Ok changed ->
            Assert.Equal(Some updated, ContactOperations.find 1 changed)
        | Error error ->
            failwithf "Expected update to succeed, but got %A" error

    [<Fact>]
    let ``delete removes an existing contact`` () =
        let contact = validContact 1 "Ali" "1234567" ""

        let contacts =
            ContactOperations.add contact ContactOperations.empty
            |> Result.defaultWith (fun error -> failwithf "%A" error)

        let result = ContactOperations.delete 1 contacts

        match result with
        | Ok remaining ->
            Assert.Empty(ContactOperations.getAll remaining)
        | Error error ->
            failwithf "Expected delete to succeed, but got %A" error

    [<Fact>]
    let ``searchByName finds matching contacts without case sensitivity`` () =
        let ali = validContact 1 "Ali Hassan" "1234567" ""
        let mona = validContact 2 "Mona" "7654321" ""

        let contacts =
            ContactOperations.add ali ContactOperations.empty
            |> Result.defaultWith (fun error -> failwithf "%A" error)
            |> fun map -> ContactOperations.add mona map
            |> Result.defaultWith (fun error -> failwithf "%A" error)

        let found = ContactOperations.searchByName "ALI" contacts

        Assert.Equal(1, List.length found)
        Assert.Equal(ali, List.head found)
