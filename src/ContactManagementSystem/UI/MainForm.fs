// MainForm.fs
// This file builds the main application window: a searchable list of contacts with
// Add, Edit, Delete and Refresh buttons.
// Its responsibility is to wire user actions (clicks, typing in the search boxes) to
// ContactOperations and to redraw the list. Event handlers only call service functions;
// there is no business logic here.
// State: the form keeps ONE reference cell holding the current immutable Map of contacts.
// Each operation returns a new Map, which replaces the old one in that cell.
// Fit in the project: Program.fs creates this form and runs it; it uses ContactForm for
// the add/edit dialog and UIHelpers for repetitive control code.

module ContactManagementSystem.UI.MainForm

open System.Drawing
open System.Windows.Forms
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

let create () : Form =
    // The only mutable thing in the app: which immutable Map is the current one.
    let contacts: Map<int, Contact> ref = ref ContactOperations.empty

    let form =
        new Form(
            Text = "Contact Management System",
            ClientSize = Size(740, 480),
            MinimumSize = Size(640, 360),
            StartPosition = FormStartPosition.CenterScreen
        )

    // ----- Search row -----
    UIHelpers.addLabel form "Search name:" 15 19
    let nameSearch = UIHelpers.addTextBox form 100 15 180
    UIHelpers.addLabel form "Search phone:" 300 19
    let phoneSearch = UIHelpers.addTextBox form 395 15 180

    // ----- Contact list -----
    let contactList =
        new ListView(
            Location = Point(15, 55),
            Size = Size(710, 360),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            HideSelection = false,
            Anchor = (AnchorStyles.Top ||| AnchorStyles.Bottom ||| AnchorStyles.Left ||| AnchorStyles.Right)
        )

    contactList.Columns.Add("Id", 50) |> ignore
    contactList.Columns.Add("Name", 200) |> ignore
    contactList.Columns.Add("Phone", 160) |> ignore
    contactList.Columns.Add("Email", 270) |> ignore
    form.Controls.Add contactList

    let countLabel =
        new Label(AutoSize = true, Location = Point(580, 436), Anchor = (AnchorStyles.Bottom ||| AnchorStyles.Right))

    form.Controls.Add countLabel

    // ----- Redraws the list using the current search texts -----
    let refresh () =
        let visible = ContactOperations.search nameSearch.Text phoneSearch.Text contacts.Value
        contactList.BeginUpdate()
        contactList.Items.Clear()
        visible |> List.iter (fun c -> contactList.Items.Add(UIHelpers.contactToRow c) |> ignore)
        contactList.EndUpdate()
        countLabel.Text <- sprintf "%d of %d contacts" (List.length visible) (Map.count contacts.Value)

    /// Stores the new Map when the operation succeeded, otherwise shows the error.
    let applyResult (outcome: Result<Map<int, Contact>, OperationError>) =
        match outcome with
        | Ok updated ->
            contacts.Value <- updated
            refresh ()
        | Error error -> UIHelpers.showError (ContactOperations.errorMessage error)

    let selectedContact () : Contact option =
        if contactList.SelectedItems.Count = 0 then
            None
        else
            let id = int (contactList.SelectedItems.[0].Text)
            ContactOperations.findContact id contacts.Value

    // ----- Button actions (they only call services) -----
    let addContact () =
        match ContactForm.show (form :> IWin32Window) None (ContactOperations.nextId contacts.Value) with
        | Some contact -> ContactOperations.addContact contact contacts.Value |> applyResult
        | None -> ()

    let editContact () =
        match selectedContact () with
        | None -> UIHelpers.showError "Please select a contact to edit."
        | Some current ->
            match ContactForm.show (form :> IWin32Window) (Some current) current.Id with
            | Some updated -> ContactOperations.updateContact updated contacts.Value |> applyResult
            | None -> ()

    let deleteContact () =
        match selectedContact () with
        | None -> UIHelpers.showError "Please select a contact to delete."
        | Some current ->
            if UIHelpers.confirm (sprintf "Delete \"%s\"?" current.Name) then
                ContactOperations.deleteContact current.Id contacts.Value |> applyResult

    let clearSearchAndRefresh () =
        UIHelpers.clearFields [ nameSearch; phoneSearch ]
        refresh ()

    // ----- Buttons -----
    let buttons =
        [ UIHelpers.addButton form "Add" 15 430 85 addContact
          UIHelpers.addButton form "Edit" 110 430 85 editContact
          UIHelpers.addButton form "Delete" 205 430 85 deleteContact
          UIHelpers.addButton form "Refresh" 300 430 85 clearSearchAndRefresh ]

    buttons |> List.iter (fun b -> b.Anchor <- (AnchorStyles.Bottom ||| AnchorStyles.Left))

    // ----- Events -----
    nameSearch.TextChanged.Add(fun _ -> refresh ())
    phoneSearch.TextChanged.Add(fun _ -> refresh ())
    contactList.DoubleClick.Add(fun _ -> editContact ())

    refresh ()
    form
