## Build each column and compare

A row is easy to read: it is one word. A column is spread over many words, and some of them may be too short to reach it.

So do what the question says. For each `k`, read column `k` from the top down into a string, skipping words with no letter there. Then compare it with word `k`.

The picture below runs this on `spa`, `pi`, `a`. Watch the columns get shorter just as the rows do.

<figure data-figure="columns"></figure>

The loop stops after the last row, though a word might reach further right. That is safe. Column 0 takes one letter from every word, so row 0 matches only if it is exactly `n` letters long, for `n` words. No later column is longer than column 0. So if every row matches its column, no word is longer than `n`.

It builds `n` columns, and each looks at `n` words. That is O(n²) time. The column string takes O(n) space, only to be compared and thrown away. We can compare the letters where they already are.

## Check every cell against its partner

Take the letter at row `i`, column `j`. It is letter `j` of row `i`. Letter `j` of column `i` comes from word `j`, so it sits at row `j`, column `i`.

Those two cells are partners: the same pair of numbers, the other way round. Every row equals its column exactly when each letter has a partner and the two are equal.

The picture below walks the same three words, letter by letter. Watch the orange letter and its blue partner sit on opposite sides of the diagonal.

<figure data-figure="walk"></figure>

There are two ways to fail. The partner can hold a different letter. Below, `aaa`, `aab`, `aaa` has a single `b`, and an `a` across from it.

<figure data-figure="differs"></figure>

Or the partner may not be there at all. Below, in `go`, `oz`, `zz`, the first four letters are fine. The fifth has nothing opposite it.

<figure data-figure="missing"></figure>

A partner is missing in two cases: word `j` is too short, or there is no word `j`. The single word `ab` shows the second. Its `b` needs a word 1. So check both before reading the partner.

### Why it's correct

If each letter of row `i` has an equal partner, column `i` starts with all of row `i`. The column could still hold more. But an extra letter there comes from a word whose number is at least the length of row `i`. When the walk reaches it, its partner would be past the end of row `i`, so the check fails.

That is why the walk visits every letter, not only those right of the diagonal. On `go`, `oz`, `zz`, a walk of that half sees one letter, finds its match and returns `true`. The answer is `false`.

### Cost

Each letter is visited at most once, and each visit reads one other letter. That is O(total letters) time. Nothing is stored but two positions and two letters, so it is O(1) space.
