// ContactForm.fs
// Modal dialog used for both Add and Edit (Name, Phone, Email, Save, Cancel).
// Input: Contact option (Some = edit, None = add). Output: Contact option
// (Some = saved, None = cancelled). For Add, the returned contact has Id = 0;
// MainForm asks the Services for the real Id.
// It calls validateContact ONLY to show errors; it contains no rules of its own.

namespace ContactManagementSystem.UI

open System.Windows.Forms
open ContactManagementSystem.Domain
open ContactManagementSystem.Services

type ContactDialog(existing: Contact option) as this =
    inherit Form()

    let nameBox = UIHelpers.createTextBox 90 20 250
    let phoneBox = UIHelpers.createTextBox 90 55 250
    let emailBox = UIHelpers.createTextBox 90 90 250
    let saveBtn = UIHelpers.createButton "Save" 90 135 120
    let cancelBtn = UIHelpers.createButton "Cancel" 220 135 120
    let mutable result : Contact option = None

    let onSave () =
        let contactId =
            match existing with
            | Some c -> c.Id
            | None -> 0

        let candidate =
            Contact.create
                contactId
                (UIHelpers.readText nameBox)
                (UIHelpers.readText phoneBox)
                (UIHelpers.readText emailBox)

        match ContactValidation.validateContact candidate with
        | Ok valid ->
            result <- Some valid
            this.DialogResult <- DialogResult.OK
            this.Close()
        | Error errs ->
            // Dialog stays open so the user can fix the data.
            errs
            |> List.map ContactValidation.errorMessage
            |> String.concat "\n"
            |> UIHelpers.showError

    do
        this.Text <-
            (match existing with
             | Some _ -> "Edit Contact"
             | None -> "Add Contact")
        this.ClientSize <- System.Drawing.Size(370, 185)
        this.FormBorderStyle <- FormBorderStyle.FixedDialog
        this.StartPosition <- FormStartPosition.CenterParent
        this.MaximizeBox <- false
        this.MinimizeBox <- false

        this.Controls.Add(UIHelpers.createLabel "Name:" 15 23)
        this.Controls.Add(UIHelpers.createLabel "Phone:" 15 58)
        this.Controls.Add(UIHelpers.createLabel "Email:" 15 93)
        this.Controls.Add(nameBox)
        this.Controls.Add(phoneBox)
        this.Controls.Add(emailBox)
        this.Controls.Add(saveBtn)
        this.Controls.Add(cancelBtn)

        cancelBtn.DialogResult <- DialogResult.Cancel
        this.AcceptButton <- (saveBtn :> IButtonControl)
        this.CancelButton <- (cancelBtn :> IButtonControl)
        saveBtn.Click.Add(fun _ -> onSave ())

        match existing with
        | Some c -> UIHelpers.fillFields c nameBox phoneBox emailBox
        | None -> ()

    member _.Result : Contact option = result

module ContactForm =

    /// Shows the dialog and returns Some contact (saved) or None (cancelled).
    let show (owner: IWin32Window) (existing: Contact option) : Contact option =
        use dlg = new ContactDialog(existing)
        dlg.ShowDialog(owner) |> ignore
        dlg.Result