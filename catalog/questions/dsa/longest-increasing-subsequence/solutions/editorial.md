## Try every subsequence

Each value is either kept or dropped, so there are 2^n choices. For each choice, check whether the kept values rise strictly, and keep the longest one that does. This is correct, but the number of choices doubles with every value. Time is O(2^n · n) and space is O(n).

## Best run ending at each value

Let `best[i]` be the longest rising run that ends at value `i`. It is 1 for that value alone, or one more than the best run ending at any earlier value that is strictly smaller. The answer is the largest `best[i]`.

Checking each value against every earlier one takes O(n²) time and O(n) space. For 2,500 values that is about 3 million pair checks.

## Smallest value that ends each run length

Keep a list `ends`, where `ends[k]` is the smallest value that can end a rising run of length k + 1. The list always rises. For each new value x, find the first entry that is not smaller than x and replace it with x. If no entry is that large, x extends the longest run, so append it. The length of the list at the end is the answer.

A smaller end never hurts: it gives every later value at least as many options.

Walk through `[4, 10, 4, 3, 8, 9]`:

| Value | Action | List after |
|---|---|---|
| 4 | append | [4] |
| 10 | append | [4, 10] |
| 4 | replace the 4 | [4, 10] |
| 3 | replace the 4 | [3, 10] |
| 8 | replace the 10 | [3, 8] |
| 9 | append | [3, 8, 9] |

The list has 3 entries, so the answer is 3. The list itself is not always a run from the input, but its length is exactly the best length.

Each value does one binary search: O(n log n) time and O(n) space.
