## Sort each row

One glance at a small row gives its largest number. Code has no glance: it sees one number at a time. And the largest may sit anywhere in the row.

One way around that is to put the row in order first. Sort a copy from smallest to largest, and the largest number is the last one.

The picture below does this for the fourth example, one row per step. Watch the last column on the right, in green.

<figure data-figure="sort-rows"></figure>

It is correct, and quick enough for these limits. But sorting answers a bigger question than the one asked. It works out the place of every number in the row, and we use only the last place.

With `m` rows and `n` columns, sorting takes O(n log n) time for each row, so O(m × n log n) in all. The sorted copy takes O(n) space and the answer O(m), so the space is O(m + n).

## Scan each row once

To find the largest number, we don't need the others in order. When two numbers share a row, the smaller one can't be the answer. So compare two, drop the smaller, and carry the larger one on.

That leaves one number to remember: the largest so far in this row. Start with the row's first number. Read the rest from left to right, and replace it whenever a larger one turns up.

The picture below reads the same grid, one number per step. Watch the crosses: each one marks a number that lost to a larger one in its row.

<figure data-figure="scan"></figure>

### Why it's correct

A number is dropped only after a larger one is seen in the same row. So the row's largest number is never dropped. When the row ends, every number in it has been read, and the one we hold is at least as large as all of them.

A tie changes nothing. We return the number itself, not where it was.

### Two ways to get it wrong

**Starting at 0.** It feels natural to begin with `best = 0`. In the row `[-8, -3, -6]`, nothing is larger than 0, so the code returns 0, a number that isn't in the row. The test `negative-trap` catches this. Starting from the row's first number is always safe, because every row has at least one.

**Carrying the last row's number on.** Each row needs a fresh start. If `best` is set once, before all the rows, a large number in one row hides the answers below it. In the picture, 9 from row 0 would also be the answer for rows 1 and 2.

### Cost

Each number is read once, so the time is O(m × n). No method can skip a number, because the one it skipped might be the largest. Beyond the answer, we keep only one number at a time. The answer holds one number per row, so the space is O(m).
