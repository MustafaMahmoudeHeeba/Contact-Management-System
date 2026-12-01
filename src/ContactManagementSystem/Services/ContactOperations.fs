// ContactOperations.fs

namespace ContactManagementSystem.Services

open ContactManagementSystem.Domain

module ContactOperations =

    let empty : Map<int, Contact> = Map.empty

    let nextId (contacts: Map<int, Contact>) : int =
        if Map.isEmpty contacts then 1
        else (contacts |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

    // Check whether a phone number already exists.
    // Phone formatting is ignored during comparison.
    let private phoneExists
        (phone: string)
        (excludeId: int option)
        (contacts: Map<int, Contact>) : bool =

        let normalizedPhone = Contact.digitsOnly phone

        contacts
        |> Map.exists (fun id contact ->
            Some id <> excludeId
            && Contact.digitsOnly contact.Phone = normalizedPhone
        )

    // Add a new contact.
    let add
        (contact: Contact)
        (contacts: Map<int, Contact>)
        : Result<Map<int, Contact>, OperationError> =

        match ContactValidation.validateContact contact with
        | Error errs -> Error (InvalidContact errs)

        | Ok valid ->
            if phoneExists valid.Phone None contacts then
                Error (DuplicatePhone valid.Phone)

            elif Map.containsKey valid.Id contacts then
                Error (DuplicateId valid.Id)

            else
                Ok (Map.add valid.Id valid contacts)

    // Update an existing contact.
    let update
        (contact: Contact)
        (contacts: Map<int, Contact>)
        : Result<Map<int, Contact>, OperationError> =

        match ContactValidation.validateContact contact with
        | Error errs -> Error (InvalidContact errs)

        | Ok valid ->
            if not (Map.containsKey valid.Id contacts) then
                Error (ContactNotFound valid.Id)

            elif phoneExists valid.Phone (Some valid.Id) contacts then
                Error (DuplicatePhone valid.Phone)

            else
                Ok (Map.add valid.Id valid contacts)

    // Delete a contact using its internal Id.
    let delete
        (id: int)
        (contacts: Map<int, Contact>)
        : Result<Map<int, Contact>, OperationError> =

        if Map.containsKey id contacts then
            Ok (Map.remove id contacts)
        else
            Error (ContactNotFound id)

    // Find a contact using its internal Id.
    let find
        (id: int)
        (contacts: Map<int, Contact>)
        : Contact option =

        Map.tryFind id contacts

    // Return all contacts.
    let getAll (contacts: Map<int, Contact>) : Contact list =
        contacts
        |> Map.toList
        |> List.map snd

    // Search contacts by name.
    let searchByName
        (text: string)
        (contacts: Map<int, Contact>) : Contact list =

        let q = (Contact.trimText text).ToLowerInvariant()

        getAll contacts
        |> List.filter (fun c ->
            q = "" || c.Name.ToLowerInvariant().Contains q
        )

    // Search contacts by phone number.
    let searchByPhone
        (text: string)
        (contacts: Map<int, Contact>) : Contact list =

        let q = Contact.digitsOnly text

        if Contact.trimText text = "" then
            getAll contacts

        elif q = "" then
            []

        else
            getAll contacts
            |> List.filter (fun c ->
                (Contact.digitsOnly c.Phone).Contains q
            )

    // Search by both name and phone.
    let search
        (nameText: string)
        (phoneText: string)
        (contacts: Map<int, Contact>) : Contact list =

        let byName =
            searchByName nameText contacts
            |> List.map (fun c -> c.Id)
            |> Set.ofList

        searchByPhone phoneText contacts
        |> List.filter (fun c ->
            Set.contains c.Id byName
        )

    // Convert operation errors into user-friendly messages.
    let errorMessage (error: OperationError) : string =

        match error with
        | InvalidContact errs ->
            errs
            |> List.map ContactValidation.errorMessage
            |> String.concat "\n"

        | DuplicateId id ->
            sprintf "A contact with Id %d already exists." id

        | DuplicatePhone phone ->
            sprintf "A contact with phone number %s already exists." phone

        | ContactNotFound id ->
            sprintf "No contact found with Id %d." id