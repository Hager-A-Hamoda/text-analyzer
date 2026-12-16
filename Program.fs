module Program

open TextAnalyzer

open System
open System.Drawing
open System.IO
open System.Windows.Forms

// Keep the colors together so the theme is easy to adjust.
module private Theme =
    let canvas = Color.FromArgb(244, 239, 251)
    let surface = Color.White
    let plum = Color.FromArgb(49, 25, 77)
    let text = Color.FromArgb(44, 28, 62)
    let muted = Color.FromArgb(100, 79, 118)
    let violet = Color.FromArgb(104, 52, 200)
    let violetHover = Color.FromArgb(86, 39, 173)
    let violetPressed = Color.FromArgb(71, 29, 147)
    let violetText = Color.FromArgb(82, 40, 148)
    let lavender = Color.FromArgb(237, 226, 251)
    let lavenderHover = Color.FromArgb(226, 211, 248)
    let lavenderPressed = Color.FromArgb(216, 197, 245)
    let editor = Color.FromArgb(250, 247, 254)
    let border = Color.FromArgb(222, 210, 239)

let createMainForm () =
    let form =
        new Form(
            Text = "Text Analyzer",
            StartPosition = FormStartPosition.CenterScreen,
            ClientSize = Size(1040, 664),
            MinimumSize = Size(820, 530),
            BackColor = Theme.canvas,
            ForeColor = Theme.text,
            AutoScaleMode = AutoScaleMode.Font
        )

    let titleFont = new Font("Segoe UI", 26.0f, FontStyle.Bold)
    let sectionFont = new Font("Segoe UI", 12.0f, FontStyle.Bold)
    let editorFont = new Font("Segoe UI", 11.0f)
    let buttonFont = new Font("Segoe UI", 10.0f, FontStyle.Bold)
    let metricFont = new Font("Segoe UI", 21.0f, FontStyle.Bold)

    form.Disposed.Add(fun _ ->
        for font in [ titleFont; sectionFont; editorFont; buttonFont; metricFont ] do
            font.Dispose())

    // The title spans the window. The two panels underneath resize with it.
    let layout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2)
    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
    layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let title =
        new Label(
            Text = "Text Analyzer",
            Font = titleFont,
            ForeColor = Theme.surface,
            BackColor = Theme.plum,
            Padding = Padding(28, 16, 28, 19),
            Margin = Padding(0),
            AutoSize = true,
            Dock = DockStyle.Fill
        )

    let body = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = Padding(24))
    body.Margin <- Padding(0)
    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.0f)) |> ignore
    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.0f)) |> ignore
    body.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let editorCard =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Theme.surface,
            Padding = Padding(18),
            Margin = Padding(0, 0, 9, 0)
        )

    editorCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    editorCard.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
    editorCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    editorCard.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore

    let inputLabel =
        new Label(Text = "Text to analyze", Font = sectionFont, AutoSize = true, Margin = Padding(0, 0, 0, 12))

    // The editor sits inside a colored frame that makes keyboard focus visible.
    let editorFrame =
        new Panel(Dock = DockStyle.Fill, Padding = Padding(1), Margin = Padding(0), BackColor = Theme.border)

    let editorInset = new Panel(Dock = DockStyle.Fill, Padding = Padding(12), BackColor = Theme.editor)

    let textInput =
        new TextBox(
            AccessibleName = "Text to analyze",
            PlaceholderText = "Type or paste your text",
            Font = editorFont,
            ForeColor = Theme.text,
            BackColor = Theme.editor,
            BorderStyle = BorderStyle.None,
            Multiline = true,
            AcceptsReturn = true,
            MaxLength = Int32.MaxValue,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            TabIndex = 0
        )

    textInput.Enter.Add(fun _ -> editorFrame.BackColor <- Theme.violet)
    textInput.Leave.Add(fun _ -> editorFrame.BackColor <- Theme.border)
    editorInset.Controls.Add textInput
    editorFrame.Controls.Add editorInset

    // Use a stronger color for Analyze so users can spot the main action.
    let createButton caption tabIndex isPrimary =
        let button =
            new Button(
                Text = caption,
                Font = buttonFont,
                AutoSize = true,
                MinimumSize = Size(108, 39),
                Padding = Padding(10, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                TabIndex = tabIndex
            )

        if isPrimary then
            button.BackColor <- Theme.violet
            button.ForeColor <- Theme.surface
            button.FlatAppearance.BorderColor <- Theme.violet
            button.FlatAppearance.MouseOverBackColor <- Theme.violetHover
            button.FlatAppearance.MouseDownBackColor <- Theme.violetPressed
        else
            button.BackColor <- Theme.lavender
            button.ForeColor <- Theme.violetText
            button.FlatAppearance.BorderColor <- Theme.border
            button.FlatAppearance.MouseOverBackColor <- Theme.lavenderHover
            button.FlatAppearance.MouseDownBackColor <- Theme.lavenderPressed

        button

    let buttons =
        new FlowLayoutPanel(
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,
            Margin = Padding(0, 14, 0, 0),
            TabIndex = 1
        )

    let loadButton = createButton "Load .txt file" 0 false
    let analyzeButton = createButton "Analyze" 1 true
    loadButton.Margin <- Padding(0, 0, 8, 0)
    analyzeButton.Margin <- Padding(0)
    buttons.Controls.Add analyzeButton
    buttons.Controls.Add loadButton

    editorCard.Controls.Add(inputLabel, 0, 0)
    editorCard.Controls.Add(editorFrame, 0, 1)
    editorCard.Controls.Add(buttons, 0, 2)

    let results =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding(9, 0, 0, 0))

    results.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    results.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
    results.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    // Each metric tile keeps the label and its value together.
    let summary =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, AutoSize = true, Margin = Padding(0))

    summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    summary.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
    summary.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore

    let addMetric column row caption =
        let margin = if column = 0 then Padding(0, 0, 6, 12) else Padding(6, 0, 0, 12)
        let tile =
            new TableLayoutPanel(
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                BackColor = Theme.lavender,
                Padding = Padding(14, 10, 14, 9),
                Margin = margin
            )

        tile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        tile.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
        tile.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore

        let heading = new Label(Text = caption, ForeColor = Theme.muted, AutoSize = true, Margin = Padding(0))

        let value =
            new Label(
                Text = "—",
                AccessibleDescription = caption,
                Font = metricFont,
                ForeColor = Theme.plum,
                AutoSize = true,
                Margin = Padding(0)
            )

        tile.Controls.Add(heading, 0, 0)
        tile.Controls.Add(value, 0, 1)
        summary.Controls.Add(tile, column, row)
        value

    let wordCount = addMetric 0 0 "Words"
    let sentenceCount = addMetric 1 0 "Sentences"
    let paragraphCount = addMetric 0 1 "Paragraphs"
    let averageLength = addMetric 1 1 "Avg. words per sentence"

    let rankingCard =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.surface,
            Padding = Padding(16),
            Margin = Padding(0)
        )

    rankingCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    rankingCard.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
    rankingCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let frequencyLabel =
        new Label(Text = "Most frequent words (top 10)", Font = sectionFont, AutoSize = true, Margin = Padding(0, 0, 0, 12))

    // A read-only grid lets the header, rows, and selection use the same palette.
    let frequencyGrid =
        new DataGridView(
            AccessibleName = "Most frequent words",
            Dock = DockStyle.Fill,
            Margin = Padding(0),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            AllowUserToResizeColumns = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Theme.surface,
            BorderStyle = BorderStyle.None,
            GridColor = Theme.border,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 32
        )

    frequencyGrid.RowTemplate.Height <- 27
    frequencyGrid.DefaultCellStyle.ForeColor <- Theme.text
    frequencyGrid.DefaultCellStyle.Padding <- Padding(8, 0, 8, 0)
    frequencyGrid.DefaultCellStyle.SelectionBackColor <- Theme.lavender
    frequencyGrid.DefaultCellStyle.SelectionForeColor <- Theme.plum
    frequencyGrid.AlternatingRowsDefaultCellStyle.BackColor <- Theme.editor
    frequencyGrid.ColumnHeadersDefaultCellStyle.BackColor <- Theme.lavender
    frequencyGrid.ColumnHeadersDefaultCellStyle.ForeColor <- Theme.plum
    frequencyGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor <- Theme.lavender
    frequencyGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor <- Theme.plum
    frequencyGrid.ColumnHeadersDefaultCellStyle.Padding <- Padding(8, 0, 8, 0)

    let wordColumn = new DataGridViewTextBoxColumn(HeaderText = "Word", SortMode = DataGridViewColumnSortMode.NotSortable)

    let countColumn =
        new DataGridViewTextBoxColumn(
            HeaderText = "Count",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            FillWeight = 28.0f,
            ValueType = typeof<int>
        )

    countColumn.DefaultCellStyle.Alignment <- DataGridViewContentAlignment.MiddleRight
    countColumn.HeaderCell.Style.Alignment <- DataGridViewContentAlignment.MiddleRight
    frequencyGrid.Columns.AddRange(wordColumn, countColumn)

    rankingCard.Controls.Add(frequencyLabel, 0, 0)
    rankingCard.Controls.Add(frequencyGrid, 0, 1)
    results.Controls.Add(summary, 0, 0)
    results.Controls.Add(rankingCard, 0, 1)
    body.Controls.Add(editorCard, 0, 0)
    body.Controls.Add(results, 1, 0)

    layout.Controls.Add(title, 0, 0)
    layout.Controls.Add(body, 0, 1)
    form.Controls.Add layout

    // Clear the old results as soon as the editor changes.
    textInput.TextChanged.Add(fun _ ->
        ResultsPresentationReset.clearResults [ wordCount; sentenceCount; paragraphCount; averageLength ] frequencyGrid)

    // Only read a file after the user confirms their selection in the dialog.
    loadButton.Click.Add(fun _ ->
        use dialog = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt", RestoreDirectory = true)

        if dialog.ShowDialog(form) = DialogResult.OK then
            match TextFileInput.loadTextFile dialog.FileName with
            | Ok text ->
                // Convert file line endings to the format the Windows editor displays.
                textInput.Text <- text.ReplaceLineEndings(Environment.NewLine)
            | Error message ->
                MessageBox.Show(form, message, "Could not load the file", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore)

    // The analysis module computes the result, and this handler updates the window.
    analyzeButton.Click.Add(fun _ ->
        let result = TextAnalysis.analyze textInput.Text
        ResultsPresentationReset.presentResult result [ wordCount; sentenceCount; paragraphCount; averageLength ] frequencyGrid)

    form.ActiveControl <- textInput
    form

[<STAThread>]
[<EntryPoint>]
let main _ =
    // Set up Windows Forms and keep the window open until the user closes it.
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    use form = createMainForm ()
    Application.Run form
    0


