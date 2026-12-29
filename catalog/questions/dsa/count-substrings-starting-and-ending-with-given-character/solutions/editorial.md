## Try every start and end

A string of 100,000 letters has about 5 billion substrings. The ones we want can overlap, sit inside each other, or be a single letter. We need to count them without listing them.

First, the slow way. Pick a start that holds `c` and walk right to the end of the string. Each time the walk meets `c`, one more substring counts. The walk begins on the start itself, so the single letter is counted too.

The picture below runs this on `papaya` with the letter `a`. In the grid, the row is the start and the column is the end. Watch which cells turn green.

<figure data-figure="every-start-and-end"></figure>

This is correct, because no start and no end is skipped. But the walk begins again from every copy of the letter. When every letter is `c`, that is about 5 billion steps. So it takes O(n²) time in the worst case, with O(1) space.

## Count the letters, then count the pairs

Look at the green cells again. They sit only where a row of an `a` meets a column of an `a`. The letters in between never decide anything.

So a substring we want is fixed by two choices: the copy of `c` it starts at, and the copy it ends at. The end can't come before the start, but both can be the same copy.

Now keep only the copies. The picture below reads the string once, and its grid has one row and one column per copy. Watch the columns grow by one cell each time.

<figure data-figure="copies-only"></figure>

The first copy ends 1 substring, the second ends 2, and copy number `k` ends `k`. The answer is `1 + 2 + ... + k`.

That sum has a short form. Take the green staircase, turn a copy of it around, and fit the two together.

<figure data-figure="two-halves"></figure>

They fill a rectangle of `k` rows and `k + 1` columns. The substrings are half of it, so the answer is `k * (k + 1) / 2`. For `papaya`, `k` is 3 and the answer is `3 * 4 / 2 = 6`.

The code only has to count the copies and use this formula. A sum like this is called a triangular number.

### Why nothing is missed

Every substring we want has one first copy and one last copy, so it is exactly one green cell. Every green cell is a real substring, because the string has letters from one copy to the other. If `c` never appears, `k` is 0 and so is the answer.

The near miss is `k * (k - 1) / 2`, which counts only pairs of two different copies. On `s = "a"` with `c = "a"` it gives 0, but the answer is 1.

### Cost

One pass counts the copies, so this is O(n) time. It keeps one number, so it is O(1) space.

Use a 64-bit integer. With 100,000 copies the answer is 5,000,050,000, and the product before halving is twice that.
