## Build each row from the same position in every word

Picking the letters is easy. Keeping each one under its own word is the hard part, because the words have different lengths.

Stand every word in a column. Row `i` then holds the letter at position `i` of each word, so there are as many rows as the longest word has letters.

A first try reads across the words and joins the letters it finds. A word that has already ended is skipped. The picture below runs that on `ABC DEFG HI`. The first three rows look right, so watch where the last letter lands.

<figure data-figure="letters-slide"></figure>

The code skipped `ABC` and left nothing in its place. `G` moved one column to the left.

So a word that has ended must still take up its place in the row. Give it a space. Filling a gap this way is called padding. Now every row starts with one character for each word, and the character for word `j` is always at place `j`.

That leaves the spaces at the end of a row, which the question wants removed. They come after the last letter, so cutting them moves no letter. A space before a letter is different: it holds that letter's column, so it stays.

The picture below runs this on the same words. Each step reads one row, shows it with its spaces, then cuts the ones at the end. Compare the third row with the last one.

<figure data-figure="hold-the-column"></figure>

Turning columns into rows like this is called a transpose. Here it is a transpose with padding, because the columns have different lengths.

### Why it's correct

Each row takes exactly one character from every word, in order. So a letter's place in the row is its word's column. The longest word sets the number of rows, so no letter is left out, and every row has at least one letter.

Trim only the right side. A trim that clears both ends returns `"G"` for the last row above, where the answer is `" G"`. `G` has moved left again.

The number of rows has its own trap. The first word may not be the longest. On `SUN MOON`, stopping after three rows loses the last `N`.

### Cost

Let `W` be the number of words and `L` the length of the longest one. Every row looks at every word once, so this is O(L × W) time. Trimming a row takes at most `W` more steps, which doesn't change that.

The rows can hold up to `L × W` characters, counting the spaces, so the space is O(L × W) too. The answer itself can be that big, for example when many short words come before one long word.
