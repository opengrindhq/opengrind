## Count in one pass

Two kinds of values are counted, and zeros belong to neither. The simplest way is to read every value and keep two counts.

Add one to `negatives` for a value below zero, and one to `positives` for a value above zero. A zero changes nothing. At the end, return the larger count. The picture below does this for the first example.

<figure data-figure="scan"></figure>

It is correct because every value is read once and lands in the right count, or in neither.

Reading `n` values takes O(n) time, and two counts take O(1) space. With at most 2,000 values this is quick. But it would work in the same way on a list in any order. We were told the list is sorted, and we never used it.

### Don't stop at a zero

It is tempting to stop reading at the first zero, since zeros don't count. But the positives come after the zeros. The picture below shows what that version misses on the test `zero-padded`.

<figure data-figure="stop-at-zero"></figure>

## Find the two boundaries

In a sorted list the negatives come first, then any zeros, then the positives. **So we don't have to count the values one by one: two positions tell us both counts.** We call these positions the boundaries.

- The first boundary is the first value that is zero or more. Its position is the number of negatives.
- The second boundary is the first value above zero. The length minus its position is the number of positives.

<figure data-figure="boundaries"></figure>

### Find a boundary without reading everything

Look at the value in the middle of the cells we don't know yet. For the first boundary, ask if it is zero or more.

- If it is, so is everything after it. The boundary is here or further left.
- If it isn't, everything before it is negative too. The boundary is further right.

Either way, one look settles about half of the unknown cells. The second search does the same, but asks if the value is above zero. In the picture below, watch how many cells each look settles.

<figure data-figure="halve"></figure>

Halving what is left like this is called binary search. Most languages have it built in: `bisect_left` and `bisect_right` in Python, `lower_bound` and `upper_bound` in C++.

### Why it is correct

A cell is settled only when the sorted order proves which side of the boundary it is on. So the boundary is never skipped, and when no cell is left there is only one place it can be.

A boundary can also be just past the end. If every value is negative, no value is zero or more, so the first search returns `n`. All `n` values are negatives. The second search returns `n` too, so there are `n - n = 0` positives.

### Where it goes wrong

- **Using one boundary for both counts.** Without the second search, zeros are counted as positive. On `zero-padded` that gives 10, and the answer is 2.
- **Ending the search range too early.** The boundary can be just past the last position. A search that leaves that place out never returns `n`. On `all-negative-equal`, five values of -5, it finds only 4 negatives, and the answer is 5.

### Cost

Each look halves what is left, so a search takes O(log n) time, and so do two. The space is O(1).

For 2,000 values that is at most 22 looks for both searches, against 2,000 reads. Both are quick at this size. The gap grows with the list.
