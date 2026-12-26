## Count every triple

A triple has three moving ends: where the first part starts, where the second part begins, and where it stops. Each one changes an XOR, and an XOR can go up or down as a part grows. So we can't tell early that a triple is hopeless.

The simplest way is to try them all. For each triple `(i, j, k)`, XOR the values of both parts and compare.

The picture below runs this on `[4, 4, 1, 5]`. The grid has a cell for every triple: the row is the whole range from `i` to `k`, the column is `j`. When it is full, read along the rows.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But 300 values make about 4.5 million triples, and each one XORs up to 300 values. That is O(n⁴) time and O(1) space, which is too slow.

The grid also shows something odd. Each row is all green or all crossed out. We will come back to it.

## Count triples with prefix XORs

First, stop working out each part from scratch.

Think of a cut as a gap between two values. Cut 0 is before the first value, and cut `m` is after the first `m` values. At each cut, keep the XOR of everything before it. This running XOR is called a prefix XOR.

A value XORed with itself is 0. So XORing the two cuts around a part cancels the values they share, and leaves the XOR of the part. The first part lies between cuts `i` and `j`. The second lies between cut `j` and the end cut, `k + 1`.

The picture below runs this on `[3, 3, 6]`.

<figure data-figure="cut-lookups"></figure>

Each triple now takes constant work. There are still about n³/6 triples, so this is O(n³) time, and O(n) space for the running XORs.

## Count matching prefix values

Now back to the rows of the first grid. Moving `j` never changed the result. The picture below shows why.

<figure data-figure="middle-cancels"></figure>

Both parts use cut `j`, so it cancels from both sides. What is left is the insight: the parts are equal exactly when the two outer cuts hold the same running XOR. The middle cut can then be any cut between them.

So we don't need triples. We need pairs of outer cuts that match, and the number of cuts between them. A start at cut `i` and an end at cut `m` have `m - i - 1` cuts between them.

Walk the cuts once, taking each as the end. For every running XOR seen so far, keep two notes: how many cuts had it, and what those cut numbers add up to. If `starts` earlier cuts match, each one leaves `m - 1` minus its own number. Together that is `starts × (m - 1) - sum`, so one lookup counts them all.

The picture below runs this on `[5, 3, 3, 6, 6]`. Watch the last step: cut 5 matches two starts, and one sum counts four triples.

<figure data-figure="matching-cuts"></figure>

The notes are two hash maps, both keyed by the running XOR.

### Why nothing is missed

Every triple has one end cut and one start cut before it. When we reach the end cut, the start is already in the notes. So each triple is counted once, at its end.

Two near misses drop triples. Adding 1 for each matching pair forgets that the middle can move. On `[2, 2, 2, 2]` it returns 4, but the answer is 6. Pairing a cut only with the nearest match forgets the earlier starts. On `[1, 2, 2, 2, 2]` it returns 3, and the answer is 6.

### Cost

There are `n + 1` cuts, each with constant work on average. So this is O(n) time. The running XORs and the two maps take O(n) space.
