// ContactValidation.fs

namespace ContactManagementSystem.Services

open ContactManagementSystem.Domain

module ContactValidation =

    let private allowedPhoneChars (c: char) =
        System.Char.IsDigit c
        || c = '+'
        || c = '('
        || c = ')'
        || c = '-'
        || c = ' '

    /// Name is required and at least 2 characters.
    let validateName (text: string) : Result<string, ValidationError> =
        let cleaned = Contact.trimText text

        if cleaned = "" then Error EmptyName
        elif cleaned.Length < 2 then Error NameTooShort
        else Ok cleaned

    /// Phone is required, from 7-15 digits.
    let validatePhone (text: string) : Result<string, ValidationError> =
        let cleaned = Contact.trimText text

        if cleaned = "" then Error EmptyPhone
        else
            let charsOk = cleaned |> Seq.forall allowedPhoneChars
            let plusOk = not (cleaned.Substring(1).Contains "+")
            let digitCount = (Contact.digitsOnly cleaned).Length

            if charsOk && plusOk && digitCount >= 7 && digitCount <= 15 then
                Ok cleaned
            else
                Error InvalidPhone

    /// Email is optional.
    let validateEmail (text: string) : Result<string, ValidationError> =
        let cleaned = Contact.trimText text

        if cleaned = "" then Ok ""
        else
            let parts = cleaned.Split('@')

            let valid =
                parts.Length = 2
                && parts.[0] <> ""
                && parts.[1].Contains "."
                && not (parts.[1].StartsWith ".")
                && not (parts.[1].EndsWith ".")
                && not (cleaned.Contains " ")

            if valid then Ok cleaned
            else Error InvalidEmail

    /// Collect all errors.
    let validateContact (contact: Contact) : Result<Contact, ValidationError list> =

        let n = validateName contact.Name
        let p = validatePhone contact.Phone
        let e = validateEmail contact.Email

        match n, p, e with
        | Ok name, Ok phone, Ok email ->
            Ok {
                contact with
                    Name = name
                    Phone = phone
                    Email = email
            }

        | _ ->
            let errors =
                [
                    match n with Error x -> yield x | _ -> ()
                    match p with Error x -> yield x | _ -> ()
                    match e with Error x -> yield x | _ -> ()
                ]

            Error errors

    /// Message for the user.
    let errorMessage (error: ValidationError) : string =

        match error with
        | EmptyName -> "Name is required."
        | NameTooShort -> "Name must be at least 2 characters."
        | EmptyPhone -> "Phone number is required."
        | InvalidPhone ->
            "Phone must have 7-15 digits and may only contain digits, + ( ) - and spaces."
        | InvalidEmail ->
            "Email is not valid (example: name@example.com)."