// ContactForm.fs
// This file builds the modal dialog used to ADD a new contact or EDIT an existing one
// (Name, Phone, Email fields plus Save and Cancel buttons).
// Its job is only user interaction: read the fields, ask ContactValidation whether the data
// is acceptable, show errors, and hand the validated Contact back to the caller.
// It does NOT add, update or store contacts; MainForm does that through ContactOperations.
// Fit in the project: MainForm calls `ContactForm.show` and receives Some contact
// (user pressed Save) or None (user cancelled).

module ContactManagementSystem.UI.ContactForm

open System.Drawing
open System.Windows.Forms
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

/// Shows the dialog. `existing` is Some contact when editing, None when adding.
/// `newId` is the Id given to a new contact.
let show (owner: IWin32Window) (existing: Contact option) (newId: int) : Contact option =
    let title =
        match existing with
        | Some _ -> "Edit Contact"
        | None -> "Add Contact"

    use form =
        new Form(
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = Size(380, 185)
        )

    UIHelpers.addLabel form "Name:" 20 24
    let nameBox = UIHelpers.addTextBox form 90 20 270
    UIHelpers.addLabel form "Phone:" 20 64
    let phoneBox = UIHelpers.addTextBox form 90 60 270
    UIHelpers.addLabel form "Email:" 20 104
    let emailBox = UIHelpers.addTextBox form 90 100 270

    existing |> Option.iter (UIHelpers.fillFields nameBox phoneBox emailBox)

    let result: Contact option ref = ref None

    let save () =
        let id =
            match existing with
            | Some contact -> contact.Id
            | None -> newId

        let candidate =
            Contact.create id (UIHelpers.readText nameBox) (UIHelpers.readText phoneBox) (UIHelpers.readText emailBox)

        match ContactValidation.validateContact candidate with
        | Ok valid ->
            result.Value <- Some valid
            form.DialogResult <- DialogResult.OK // closes the dialog
        | Error errors ->
            errors
            |> List.map ContactValidation.errorMessage
            |> String.concat System.Environment.NewLine
            |> UIHelpers.showError

    let saveButton = UIHelpers.addButton form "Save" 180 140 85 save
    let cancelButton = UIHelpers.addButton form "Cancel" 275 140 85 ignore
    cancelButton.DialogResult <- DialogResult.Cancel
    form.AcceptButton <- saveButton
    form.CancelButton <- cancelButton

    form.ShowDialog(owner) |> ignore
    result.Value
