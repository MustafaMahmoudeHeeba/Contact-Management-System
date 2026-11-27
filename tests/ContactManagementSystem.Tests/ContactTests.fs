// ContactTests.fs
// This file tests the Domain layer (the Contact record and its helpers) and the
// validation rules in ContactValidation.
// The tests run without any Windows Forms code: they only call pure functions.
// It does NOT test collection operations (add/delete/search); see ContactOperationsTests.fs.
// Fit in the project: Member 4 uses these tests to protect the Domain and validation
// behaviour whenever teammates change those files.

module ContactManagementSystem.Tests.ContactTests

open Xunit
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

// ---------- Contact record ----------

[<Fact>]
let ``create trims the text fields`` () =
    let contact = Contact.create 1 "  Alice  " " 0101234567 " " a@b.com "
    Assert.Equal({ Id = 1; Name = "Alice"; Phone = "0101234567"; Email = "a@b.com" }, contact)

[<Fact>]
let ``create turns null text into empty strings`` () =
    let contact = Contact.create 1 null null null
    Assert.Equal("", contact.Name)
    Assert.Equal("", contact.Phone)
    Assert.Equal("", contact.Email)

[<Fact>]
let ``records with the same values are equal`` () =
    let a = Contact.create 1 "Alice" "0101234567" ""
    let b = Contact.create 1 "Alice" "0101234567" ""
    Assert.Equal(a, b)

[<Fact>]
let ``copy-and-update leaves the original contact unchanged`` () =
    let original = Contact.create 1 "Alice" "0101234567" ""
    let renamed = { original with Name = "Alicia" }
    Assert.Equal("Alice", original.Name)
    Assert.Equal("Alicia", renamed.Name)

[<Fact>]
let ``digitsOnly removes phone formatting`` () =
    Assert.Equal("201005551234", Contact.digitsOnly "+20 (100) 555-1234")

// ---------- validateName ----------

[<Theory>]
[<InlineData("")>]
[<InlineData("   ")>]
let ``empty name is rejected`` (name: string) =
    Assert.Equal(Error EmptyName, ContactValidation.validateName name)

[<Fact>]
let ``null name is rejected`` () =
    Assert.Equal(Error EmptyName, ContactValidation.validateName null)

[<Fact>]
let ``one-character name is too short`` () =
    Assert.Equal(Error NameTooShort, ContactValidation.validateName "A")

[<Fact>]
let ``valid name is returned trimmed`` () =
    Assert.Equal(Ok "Alice", ContactValidation.validateName "  Alice ")

// ---------- validatePhone ----------

[<Theory>]
[<InlineData("0101234567")>]
[<InlineData("+20 100 555 1234")>]
[<InlineData("(02) 555-0199")>]
let ``valid phone numbers are accepted`` (phone: string) =
    Assert.Equal(Ok phone, ContactValidation.validatePhone phone)

[<Theory>]
[<InlineData("12345")>]
[<InlineData("abc1234567")>]
[<InlineData("010+1234567")>]
[<InlineData("1234567890123456")>]
let ``invalid phone numbers are rejected`` (phone: string) =
    Assert.Equal(Error InvalidPhone, ContactValidation.validatePhone phone)

[<Fact>]
let ``empty phone is rejected`` () =
    Assert.Equal(Error EmptyPhone, ContactValidation.validatePhone "")

// ---------- validateEmail ----------

[<Fact>]
let ``empty email is allowed because it is optional`` () =
    Assert.Equal(Ok "", ContactValidation.validateEmail "")

[<Fact>]
let ``well-formed email is accepted`` () =
    Assert.Equal(Ok "alice@example.com", ContactValidation.validateEmail "alice@example.com")

[<Theory>]
[<InlineData("alice")>]
[<InlineData("alice@")>]
[<InlineData("alice@example")>]
[<InlineData("a b@example.com")>]
let ``malformed email is rejected`` (email: string) =
    Assert.Equal(Error InvalidEmail, ContactValidation.validateEmail email)

// ---------- validateContact ----------

[<Fact>]
let ``valid contact passes and is normalized`` () =
    let raw = { Id = 1; Name = " Alice "; Phone = "0101234567"; Email = "" }
    let expected = { Id = 1; Name = "Alice"; Phone = "0101234567"; Email = "" }
    Assert.Equal(Ok expected, ContactValidation.validateContact raw)

[<Fact>]
let ``invalid contact reports every error at once`` () =
    let raw = { Id = 1; Name = ""; Phone = "12"; Email = "nope" }
    let expected: Result<Contact, ValidationError list> = Error [ EmptyName; InvalidPhone; InvalidEmail ]
    Assert.Equal(expected, ContactValidation.validateContact raw)

[<Fact>]
let ``every validation error has a non-empty message`` () =
    [ EmptyName; NameTooShort; EmptyPhone; InvalidPhone; InvalidEmail ]
    |> List.iter (fun e -> Assert.False(System.String.IsNullOrWhiteSpace(ContactValidation.errorMessage e)))
