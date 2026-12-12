namespace ContactManagementSystem.Tests

open Xunit
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

module ContactTests =

    [<Fact>]
    let ``create trims contact fields`` () =
        let contact = Contact.create 1 "  Ali  " " 1234567 " " ali@mail.com "
        Assert.Equal("Ali", contact.Name)
        Assert.Equal("1234567", contact.Phone)
        Assert.Equal("ali@mail.com", contact.Email)

    [<Fact>]
    let ``digitsOnly removes phone formatting`` () =
        Assert.Equal("20123456789", Contact.digitsOnly " +20 (123) 456-789 ")

    [<Fact>]
    let ``validateName rejects empty and accepts valid name`` () =
        Assert.Equal(Error EmptyName, ContactValidation.validateName "  ")
        Assert.Equal(Ok "Ali", ContactValidation.validateName " Ali ")

    [<Fact>]
    let ``validatePhone accepts valid phone and rejects short phone`` () =
        Assert.Equal(Ok "123-4567", ContactValidation.validatePhone "123-4567")
        Assert.Equal(Error InvalidPhone, ContactValidation.validatePhone "12345")

    [<Fact>]
    let ``validateEmail allows empty email and rejects invalid email`` () =
        Assert.Equal(Ok "", ContactValidation.validateEmail "")
        Assert.Equal(Error InvalidEmail, ContactValidation.validateEmail "not-an-email")
