## Compare the counts of each value

Reversing a run of two neighbours swaps them. Swaps of neighbours can put the items in any order, so the order of `arr` doesn't limit what you can reach. Only the values matter, and how many times each one appears.

So the question becomes: do `target` and `arr` hold the same values with the same counts?

## Sort both and compare

Sort a copy of each array and check that the results are equal. Sorting puts equal values side by side, so equal sorted lists mean equal counts. This takes O(n log n) time and O(n) space.

## Count occurrences

Walk `target` and add one to a count for each value. Walk `arr` and subtract one for each value. If every count ends at zero, the two arrays hold the same values the same number of times. This takes O(n) time and O(n) space, and it is the one to use.

On the first example, `target = [5, 1, 5, 2]` and `arr = [1, 5, 2, 5]`:

| Value | After target | After arr |
|---|---|---|
| 5 | +2 | 0 |
| 1 | +1 | 0 |
| 2 | +1 | 0 |

Every count is zero, so the answer is `true`.
