// ContactOperations.fs
// This file contains the main business logic of the application: add, update, delete,
// find, search and list contacts.
// Contacts live in an immutable Map<int, Contact> (key = contact Id). Every operation
// takes the current Map and RETURNS A NEW Map; nothing is ever modified in place.
// Operations that can fail return Result<_, OperationError> instead of throwing.
// It must NOT know anything about Windows Forms, and it keeps no global state.
// Fit in the project: the UI calls these functions and keeps the latest Map;
// the tests call them directly without any GUI.

namespace ContactManagementSystem.Services

open ContactManagementSystem.Domain

module ContactOperations =

    let empty : Map<int, Contact> = Map.empty

    let nextId (contacts: Map<int, Contact>) : int =
        if Map.isEmpty contacts then 1
        else (contacts |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

    let add (contact: Contact) (contacts: Map<int, Contact>) : Result<Map<int, Contact>, OperationError> =
        match ContactValidation.validateContact contact with
        | Error errs -> Error (InvalidContact errs)
        | Ok valid ->
            if Map.containsKey valid.Id contacts then Error (DuplicateId valid.Id)
            else Ok (Map.add valid.Id valid contacts)

    let update (contact: Contact) (contacts: Map<int, Contact>) : Result<Map<int, Contact>, OperationError> =
        match ContactValidation.validateContact contact with
        | Error errs -> Error (InvalidContact errs)
        | Ok valid ->
            if Map.containsKey valid.Id contacts then Ok (Map.add valid.Id valid contacts)
            else Error (ContactNotFound valid.Id)

    let delete (id: int) (contacts: Map<int, Contact>) : Result<Map<int, Contact>, OperationError> =
        if Map.containsKey id contacts then Ok (Map.remove id contacts)
        else Error (ContactNotFound id)

    let find (id: int) (contacts: Map<int, Contact>) : Contact option =
        Map.tryFind id contacts

    let getAll (contacts: Map<int, Contact>) : Contact list =
        contacts |> Map.toList |> List.map snd 

    let searchByName (text: string) (contacts: Map<int, Contact>) : Contact list =
        let q = (Contact.trimText text).ToLowerInvariant()
        getAll contacts
        |> List.filter (fun c -> q = "" || c.Name.ToLowerInvariant().Contains q)

    let searchByPhone (text: string) (contacts: Map<int, Contact>) : Contact list =
        let q = Contact.digitsOnly text
        if Contact.trimText text = "" then getAll contacts
        elif q = "" then []  
        else
            getAll contacts
            |> List.filter (fun c -> (Contact.digitsOnly c.Phone).Contains q)

    let search (nameText: string) (phoneText: string) (contacts: Map<int, Contact>) : Contact list =
        let byName = searchByName nameText contacts |> List.map (fun c -> c.Id) |> Set.ofList
        searchByPhone phoneText contacts
        |> List.filter (fun c -> Set.contains c.Id byName)

    let errorMessage (error: OperationError) : string =
        match error with
        | InvalidContact errs ->
            errs |> List.map ContactValidation.errorMessage |> String.concat "\n"
        | DuplicateId id -> sprintf "A contact with Id %d already exists." id
        | ContactNotFound id -> sprintf "No contact found with Id %d." id
