namespace ContactManagementSystem.Domain

type Contact =
    {
        Id: int
        Name: string
        Phone: string
        Email: string
    }

module Contact =


    let trimText (text: string) =
        if isNull text then
            ""
        else
            text.Trim()


    let digitsOnly (text: string) =
        text
        |> trimText
        |> Seq.filter System.Char.IsDigit
        |> System.String.Concat

    let normalize (contact: Contact) =
        {
            contact with
                Name = trimText contact.Name
                Phone = trimText contact.Phone
                Email = trimText contact.Email
        }


    let create id name phone email =
        {
            Id = id
            Name = trimText name
            Phone = trimText phone
            Email = trimText email
        }