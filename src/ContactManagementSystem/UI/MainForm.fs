// MainForm.fs
// The main window: contact list, search-by-name and search-by-phone boxes,
// and Add / Edit / Delete / Refresh buttons.
// It holds ONE reference to the current Map and replaces it with the new Map
// returned by ContactOperations. All rules, searching and Id generation stay in Services.

namespace ContactManagementSystem.UI

open System.Drawing
open System.Windows.Forms
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

type MainForm() as this =
    inherit Form()

    let mutable contacts : Map<int, Contact> = ContactOperations.empty

    let nameSearch = UIHelpers.createTextBox 125 15 180
    let phoneSearch = UIHelpers.createTextBox 455 15 180

    let list =
        new ListView(
            Location = Point(15, 50),
            Size = Size(715, 380),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            HideSelection = false
        )

    let addBtn = UIHelpers.createButton "Add" 15 445 100
    let editBtn = UIHelpers.createButton "Edit" 125 445 100
    let deleteBtn = UIHelpers.createButton "Delete" 235 445 100
    let refreshBtn = UIHelpers.createButton "Refresh" 345 445 100

    let refreshList () =
        list.BeginUpdate()
        list.Items.Clear()
        ContactOperations.search nameSearch.Text phoneSearch.Text contacts
        |> List.iter (fun c -> list.Items.Add(UIHelpers.contactToRow c) |> ignore)
        list.EndUpdate()

    let selectedId () : int option =
        if list.SelectedItems.Count = 0 then None
        else Some (unbox<int> list.SelectedItems.[0].Tag)

    let applyResult (result: Result<Map<int, Contact>, OperationError>) =
        match result with
        | Ok newMap ->
            contacts <- newMap
            refreshList ()
        | Error err -> UIHelpers.showError (ContactOperations.errorMessage err)

    let onAdd () =
        match ContactForm.show this None with
        | None -> ()
        | Some c ->
            let withId = { c with Id = ContactOperations.nextId contacts }
            applyResult (ContactOperations.add withId contacts)

    let onEdit () =
        match selectedId () with
        | None -> UIHelpers.showInfo "Please select a contact."
        | Some id ->
            match ContactOperations.find id contacts with
            | None -> UIHelpers.showError (ContactOperations.errorMessage (ContactNotFound id))
            | Some existing ->
                match ContactForm.show this (Some existing) with
                | None -> ()
                | Some edited -> applyResult (ContactOperations.update edited contacts)

    let onDelete () =
        match selectedId () with
        | None -> UIHelpers.showInfo "Please select a contact."
        | Some id ->
            if UIHelpers.confirm "Are you sure you want to delete this contact?" then
                applyResult (ContactOperations.delete id contacts)

    let onRefresh () =
        UIHelpers.clearFields [ nameSearch; phoneSearch ]
        refreshList ()

    do
        this.Text <- "Contact Management System"
        this.ClientSize <- Size(745, 490)
        this.MinimumSize <- Size(640, 360)
        this.StartPosition <- FormStartPosition.CenterScreen

        list.Columns.Add("Id", 50) |> ignore
        list.Columns.Add("Name", 200) |> ignore
        list.Columns.Add("Phone", 160) |> ignore
        list.Columns.Add("Email", 260) |> ignore

        // Resize behaviour
        list.Anchor <- AnchorStyles.Top ||| AnchorStyles.Bottom ||| AnchorStyles.Left ||| AnchorStyles.Right
        for b in [ addBtn; editBtn; deleteBtn; refreshBtn ] do
            b.Anchor <- AnchorStyles.Bottom ||| AnchorStyles.Left

        this.Controls.Add(UIHelpers.createLabel "Search by name:" 15 18)
        this.Controls.Add(nameSearch)
        this.Controls.Add(UIHelpers.createLabel "Search by phone:" 345 18)
        this.Controls.Add(phoneSearch)
        this.Controls.Add(list)
        this.Controls.Add(addBtn)
        this.Controls.Add(editBtn)
        this.Controls.Add(deleteBtn)
        this.Controls.Add(refreshBtn)

        addBtn.Click.Add(fun _ -> onAdd ())
        editBtn.Click.Add(fun _ -> onEdit ())
        deleteBtn.Click.Add(fun _ -> onDelete ())
        refreshBtn.Click.Add(fun _ -> onRefresh ())
        list.DoubleClick.Add(fun _ -> onEdit ())
        nameSearch.TextChanged.Add(fun _ -> refreshList ())
        phoneSearch.TextChanged.Add(fun _ -> refreshList ())

        refreshList ()