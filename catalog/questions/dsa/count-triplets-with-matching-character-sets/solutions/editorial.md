## Check every triple

A triple has three moving parts: where the left piece starts, where the string is split, and where the right piece ends. A string of 5,000 letters has about 21 billion of them.

Start by checking each one. Call the start of the right piece `m`, so `m = j + 1`. For each `m`, grow the left piece backwards from `m - 1`. For each left piece, grow the right piece forwards from `m`.

To compare two sets quickly, keep each one as an integer with one bit per letter. Bit 0 is `a`, bit 1 is `b`, and so on. This is called a bitmask. Adding a letter turns its bit on, and two sets are equal when the integers are equal.

The picture below runs this on `abab`. Every blank cell is one triple, and each step settles one cell.

<figure data-figure="every-triple"></figure>

Nothing is skipped, so the count is right. But there are three nested loops, so it takes O(n³) time. It uses O(1) space.

## Sweep the splits

Look at what happens when a right piece grows. Most new letters are repeats, and a repeat leaves the set as it was. **The set changes only when the piece meets a letter for the first time, which happens at most 26 times.**

So for a fixed `m`, the right ends fall into at most 26 groups. Each group is a run of neighbouring ends that share one set. A group starts at a new letter and stops just before the next new letter.

To find the groups, walk `m` from right to left and remember the nearest position of each letter at or after `m`. Those positions, in order, are where the groups start. The picture below does this for `abbba`. Watch each run of cells take one colour in a single step.

<figure data-figure="right-groups"></figure>

Left pieces work the same way, mirrored. Now `m` walks from left to right, and we remember the nearest position of each letter before `m`. The left starts fall into at most 26 groups too.

Take one group of left starts and look up its set among the right groups for the same `m`. If the set is there, every start in the left group goes with every end in the right group. That gives starts × ends triples. If the set isn't there, none of those starts can count.

The picture below runs this on `abbba`. The grid again has a cell for every triple, but now a step settles whole rows of a group at once.

<figure data-figure="blocks"></figure>

Seven steps settle all 20 triples. The green cells come from four products: 2, 1, 2 and 1, which add up to 6.

### Why nothing is missed

Every triple has one split, one left start and one right end. That start is in exactly one left group, and that end is in exactly one right group. The triple counts only when the two groups have the same set. So each matching triple is inside exactly one product.

The sizes of the groups matter. Adding 1 for each shared set, instead of starts × ends, returns 2 on `zzz`, where the answer is 4.

It is also not enough to compare how many different letters each piece has. On `abcd`, the pieces `ab` and `cd` have two each, but they share none. That mistake returns 4 there, and the answer is 0.

### Cost

Each split handles at most 26 letters on each side. Sorting 26 positions and looking up 26 sets is a fixed amount of work, whatever the length of the string. So the time is O(n). The right groups are stored for every `m`, at most 26 each, so the space is O(n).

The total can pass 20 billion when all the letters are equal, so keep it in a 64-bit integer.
