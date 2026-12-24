## Weight each letter by its place

A one-letter name is easy: count along the alphabet, from 1 for A to 26 for Z. In a longer name, the same letter counts for more. The B in `BA` can't be worth just 2, because 52 columns come before `BA`.

Ordinary numbers work this way too. In 30, the 3 is worth three tens. A place is worth ten times the place on its right, because there are ten digits. Here there are 26 letters, so each place is worth 26 times the one on its right.

So work out each letter's value, multiply it by the worth of its place, and add everything up. The picture below does this for `BZC`.

<figure data-figure="by-place"></figure>

Look at the Z. Its value is 26, not 0. A spreadsheet has no letter for zero, so its letters count from 1 to 26 where our digits count from 0 to 9.

### Cost

The worth of a place is worked out from scratch for every letter: 26 × 26 × 26, and so on. A name of `n` letters needs up to `n - 1` multiplications for each letter. That is O(n²) time at most, and O(1) space. It is fine for seven letters, but the work repeats.

## Grow one total, letter by letter

Lay the sheet out in rows, each running from A to Z. All the names in a row share the letters in front, and only the last letter changes. The picture below shows the first three rows.

<figure data-figure="sheet-rows"></figure>

`B` is column 2, and exactly two full rows are above the row of names starting with B. That is no accident. Going down the rows, the letters in front are nothing, then A, then B: the column names themselves, in order. **So the column number of the letters in front is the number of full rows above.**

Each full row holds 26 columns. That gives one rule for adding a letter to a name:

`total × 26 + the letter's value`

Start with a total of 0 and read the letters from left to right. After each letter, the total is the column number of the name so far. The next letter uses that total as its count of full rows.

The picture below runs this on `BZC`. The alphabet at the bottom counts how far along its own row each letter is.

<figure data-figure="grow"></figure>

The answer is the same, 2031, and no place's worth was ever worked out. The B was multiplied by 26 twice along the way, once for each letter after it.

### Why it's correct

The rule holds for the first letter: no rows are above it, so the total is its value. Each later step starts from a correct column number and counts every column up to the longer name. So the total is still correct after the last letter.

Two slips break it. The first is giving Z the value 0, which happens if you take each value modulo 26 (the remainder after dividing by 26). On `ZZ` that returns 0, but the answer is 702. The second is counting A as 0. On `A` that returns 0, but the answer is 1.

### Cost

Each letter takes one multiplication and one addition, so a name of `n` letters takes O(n) time. Only a few numbers are kept, so it is O(1) space.
