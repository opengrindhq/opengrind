## Undo the operations

Starting from zeros, every operation is a guess. Should you add now, or double first? The target doesn't tell you.

So start from the target and go back to zeros. Undoing an add takes 1 off one entry. Undoing a doubling halves every entry at once.

Going back, each move is clear. A doubling leaves every entry even. So an odd entry must have had an add after the last doubling, and you can take that 1 off. Once every entry is even, halve the whole array.

The picture below does this on the first example. Blue entries are odd. Watch each row lose its blue ones, then halve into the next row.

<figure data-figure="undo"></figure>

That is 4 adds and 2 doublings, so 6 operations. Read the rows from the bottom up, and you have the order to do them in.

### Why halving early is best

When every entry is even, you could keep taking ones off instead. It never helps. Two adds to an entry after a doubling do the work of one add before it.

What if the array was never doubled at all? Then an entry of 6 took 6 adds. Doing 3 adds and a doubling takes 4. Even an entry of 2 costs the same both ways. So halving is never worse.

### Cost

Each pass halves the largest value, `V`, so there are about log V passes. For values up to a billion that is 30. Each pass reads all `n` entries, which makes O(n log V) time. The working copy takes O(n) space.

This is fast enough. But it rewrites the whole array up to 30 times, only to count.

## Count the ones, then the doublings

Look at what each pass asked: is this entry odd? That reads the last binary digit, the one for 1s. Halving then drops that digit and brings the next one to the end.

The picture below repeats the same run. This time it writes 1 for each odd entry and 0 for each even one. The columns fill from the right.

<figure data-figure="digits"></figure>

Each row has become its number in binary. So we don't need the passes at all:

- **Adds.** Every 1 digit is one add. Count the ones in every number. Adds are never shared, because each changes one entry.
- **Doublings.** A number with `d` digits is doubled `d - 1` times after its first add. All entries double together, so the longest number covers the rest. Count its doublings only.

The picture below reads both counts straight off the numbers.

<figure data-figure="count"></figure>

### Why the doublings are counted once

It is tempting to give each number its own doublings. On `nums = [8, 3]`, that counts 3 doublings for 8 and 1 more for 3, and returns 7. The answer is 6. The 3 joins in later: its first add comes just before the last doubling.

An array of zeros is the other trap. Its longest number has no digits in use, and `longest - 1` would be -1. Zeros need no doublings, so stop at 0.

### Cost

Each number is read once. Counting its binary digits takes at most 30 steps here, which makes O(n log V) time. Only a few counters are kept, so it is O(1) space. Counting the 1 digits of a number is often called its popcount, and many languages have it built in.
