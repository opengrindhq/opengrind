## Compare every pair

A repeated letter can be anywhere later in the text. It may also hide behind a capital: the `H` of `Hello` would match a later `h`.

Lowercasing the whole text first settles the capitals. Then the simplest way is to take each letter and compare it with every character after it. If two match, some letter repeats.

The picture below runs this on `Hello`. The grid has a cell for every pair of letters, and each check settles one cell.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. A space or a digit must never start a comparison, or two spaces would look like a repeat.

### Cost

Two nested loops look like O(n²), but here they can't get that slow. There are only 26 letters, so at most 26 of them can go by without finding a match. Each one reads the rest of the text once. That is O(26 n) time, which is O(n) for a fixed alphabet. The lowercase copy takes O(n) space.

Still, the same characters are read up to 26 times. Each new letter starts again, because nothing is remembered from the letters before it.

## Remember the letters seen

Turn the question round. Instead of asking "does this letter come again later?", ask "did this letter come earlier?" If we note each letter as we pass it, one look at our notes answers that.

There are only 26 letters, so the notes are 26 boxes. Read each character once:

- If it is not a letter, skip it.
- Put it in lowercase and look in its box. If the box is filled, return `false`.
- Otherwise fill the box and move on.

If the text ends with no filled box met, return `true`.

The picture below runs this on `Bridge Tab`. Watch the box of `b`: the capital `B` fills it at the start, and the small `b` finds it filled at the end.

<figure data-figure="letter-boxes"></figure>

Notes that answer "is this one here?" in one look are called a hash set. Python and JavaScript use one here. C++ and Java use a list of 26 true or false values, which does the same job.

### Why nothing is missed

Take any letter that appears twice. When we reach its second place, the first has already been read, so its box is filled and we return `false`. And a box is only ever filled by its own letter, so a filled box always means a real repeat.

The look must come before the fill. Fill first, and every letter finds itself: the text `a` would wrongly return `false`.

### The capital trap

The next picture runs a near-miss on the same text. It keeps each letter as written, without lowercasing.

<figure data-figure="capitals-apart"></figure>

`B` and `b` are different characters to the computer, so the code never sees the repeat. Lowercase each letter before the look and before the fill.

### Cost

Each character is read once, with one look and at most one fill. That is O(n) time. The boxes never number more than 26, however long the text is, so the space is O(1).
