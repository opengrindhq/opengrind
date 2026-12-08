## Check every triple

Pick any three positions. Sort their values so the largest is last, then test whether the two smaller squares add up to the square of the largest. Trying all triples is correct, but there are about n cubed over six of them, so this is O(n^3) time and O(1) space. For 1000 values that is far too many.

## Sorted squares with two pointers

Square every value and sort the squares. Every triple has a largest side, and its square sits at some position k in the sorted list, with its two legs before k.

For each k from the top down to 2, set `i` to the start and `j` to k minus 1. If the two squares sum to less than the target, the sum must grow, so move `i` up. If the sum is more than the target, move `j` down. If it equals the target, return true. If the pointers meet, this target has no pair, so try the next smaller k.

Walk through the first example, `[10, 2, 6, 8, 1]`. The sorted squares are 1, 4, 36, 64, 100. The target is 100 at position 4. Pair 1 with 64 to get 65, too small, so move `i` up. Pair 4 with 64 to get 68, still too small. Pair 36 with 64 to get 100, a match. Return true.

Each target costs at most n steps, so the whole check is O(n^2) time and O(n) space for the sorted squares.
