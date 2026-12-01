// Program.fs
// Entry point: enable visual styles, create MainForm and run it. Nothing else.

module ContactManagementSystem.Program

open System
open System.Windows.Forms
open ContactManagementSystem.UI

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(new MainForm())
    0