// UIHelpers.fs
// This file contains small reusable Windows Forms helpers: message boxes, creating
// labels/text boxes/buttons at a position, reading text from a control, clearing and
// filling input fields, and converting a Contact into a ListView row.
// It must NOT contain business rules (validation, searching, add/delete logic);
// those belong to the Services layer.
// Fit in the project: ContactForm and MainForm use these helpers so that they stay
// short and focused on layout and user interaction.

module ContactManagementSystem.UI.UIHelpers

open System.Drawing
open System.Windows.Forms
open ContactManagementSystem.Domain

// ---------- Messages ----------

let showError (message: string) : unit =
    MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore

let showInfo (message: string) : unit =
    MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore

/// Asks a Yes/No question; true when the user clicked Yes.
let confirm (message: string) : bool =
    MessageBox.Show(message, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes

// ---------- Creating controls ----------

let addLabel (parent: Control) (text: string) (x: int) (y: int) : unit =
    parent.Controls.Add(new Label(Text = text, Location = Point(x, y), AutoSize = true))

let addTextBox (parent: Control) (x: int) (y: int) (width: int) : TextBox =
    let textBox = new TextBox(Location = Point(x, y), Width = width)
    parent.Controls.Add textBox
    textBox

let addButton (parent: Control) (text: string) (x: int) (y: int) (width: int) (onClick: unit -> unit) : Button =
    let button = new Button(Text = text, Location = Point(x, y), Width = width)
    button.Click.Add(fun _ -> onClick ())
    parent.Controls.Add button
    button

// ---------- Reading and writing control values ----------

let readText (textBox: TextBox) : string = textBox.Text.Trim()

let clearFields (textBoxes: TextBox list) : unit =
    textBoxes |> List.iter (fun textBox -> textBox.Clear())

let fillFields (nameBox: TextBox) (phoneBox: TextBox) (emailBox: TextBox) (contact: Contact) : unit =
    nameBox.Text <- contact.Name
    phoneBox.Text <- contact.Phone
    emailBox.Text <- contact.Email

/// One row of the contact list: Id, Name, Phone, Email.
let contactToRow (contact: Contact) : ListViewItem =
    ListViewItem([| string contact.Id; contact.Name; contact.Phone; contact.Email |])
