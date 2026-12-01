// UIHelpers.fs
// Small reusable helpers for Windows Forms: message boxes, control creators,
// reading/clearing/filling text boxes, and turning a Contact into a list row.
// It must NOT contain business rules (validation, searching, Id generation).
// Fit in the project: ContactForm and MainForm use these to keep their code short.

namespace ContactManagementSystem.UI

open System.Drawing
open System.Windows.Forms
open ContactManagementSystem.Domain

module UIHelpers =

    let showError (message: string) =
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore

    let showInfo (message: string) =
        MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore

        /// Yes/No confirmation. Returns true when the user presses Yes.
    let confirm (message: string) : bool =
        let answer =
            MessageBox.Show(message, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        answer = DialogResult.Yes

    let createLabel (text: string) (x: int) (y: int) : Label =
        new Label(Text = text, Location = Point(x, y), AutoSize = true)

    let createTextBox (x: int) (y: int) (width: int) : TextBox =
        new TextBox(Location = Point(x, y), Width = width)

    let createButton (text: string) (x: int) (y: int) (width: int) : Button =
        new Button(Text = text, Location = Point(x, y), Width = width)

    let readText (tb: TextBox) : string = tb.Text

    let clearFields (boxes: TextBox list) : unit =
        boxes |> List.iter (fun tb -> tb.Clear())

    let fillFields (contact: Contact) (nameBox: TextBox) (phoneBox: TextBox) (emailBox: TextBox) : unit =
        nameBox.Text <- contact.Name
        phoneBox.Text <- contact.Phone
        emailBox.Text <- contact.Email

    /// One list row: Id, Name, Phone, Email. The Id is also kept in Tag.
    let contactToRow (contact: Contact) : ListViewItem =
        let item = new ListViewItem(string contact.Id)
        item.SubItems.Add(contact.Name) |> ignore
        item.SubItems.Add(contact.Phone) |> ignore
        item.SubItems.Add(contact.Email) |> ignore
        item.Tag <- box contact.Id
        item