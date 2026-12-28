## Walk the diagonals

The text was scattered. Two letters that sit side by side in it are far apart in `encoded_text`, and nothing in the string marks where a row begins.

We could copy the string into a real grid and read the diagonals off that. It works, but the copy holds every character a second time. The string already is the grid, written on one line.

### Finding a cell in the string

Every row has the same length, `cols = len(encoded_text) / rows`. The rows sit one after another. So a cell comes after all the whole rows above it, then after the cells before it in its own row:

`position = row × cols + col`

The picture below cuts the fourth example into its rows, then finds one cell.

<figure data-figure="cut-into-rows"></figure>

### Reading along the diagonals

Now read the characters in the order they were written. Start on the top row, take a character, then move one row down and one column right. Stop when the row or the column leaves the grid. Then start again on the top row, one column further along.

The picture below does this for the same string. Watch the spaces: one belongs to the text, and two don't.

<figure data-figure="walk"></figure>

The code never builds the grid. It keeps a row and a column, and looks up one position at a time. Following the moves of the writer one by one like this is called simulation.

### Dropping the filler

The grid often has more cells than the text needs. The extra cells hold spaces, and the walk reads the ones it passes like any other cell. On `encoded_text = "a  b"` with 2 rows, the answer should be `"ab"`. The picture below returns everything it read.

<figure data-figure="kept-filler"></figure>

So remove the spaces at the end, and only there. A space in the middle belongs to the text, and so does one at the front.

### Why it's correct

The walk visits the cells in the same order the writer filled them. So the text comes out first, in order, and any filler comes after it. The original never ends with a space. Every space at the end of what we read must therefore be filler, and removing them leaves exactly the text.

The cells below the first diagonal are never visited. The writer never went there either, so they hold nothing we need.

### Cost

Each cell is read at most once, and finding it takes constant work. Removing the spaces at the end is one more pass at most. That is O(n) time for a string of `n` characters. The characters we collect take O(n) space, and the grid itself takes none.
