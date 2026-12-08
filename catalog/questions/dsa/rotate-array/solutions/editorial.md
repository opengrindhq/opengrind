## Move one place, k times

Each single move takes the last value and puts it at the front. Repeat that k times and the list is right. But a count near 100,000 on a list of 100,000 values is about 10 billion moves: O(n·k) time, O(1) space. It's correct, just far too slow.

## Copy each value to its new place

The value at index `i` ends up at index `(i + k) mod n`. Make a new list, write every value to its new index, then copy the new list back over `nums`. One pass does it: O(n) time, but O(n) extra space.

## Reverse the whole list, then the two parts

First reduce `k` to `k mod n`, because moving a list of `n` values `n` places changes nothing.

Reversing the whole list brings the last `k` values to the front, but in backwards order. Reverse those first `k` values, and then reverse the rest. Both blocks now read in their original order, and they are in the right places.

Take `nums = [7, 8, 9]` with `k = 5`. Since `5 mod 3 = 2`, we rotate by 2:

| Step | Range reversed | List |
|---|---|---|
| Start | | 7, 8, 9 |
| Reverse everything | 0 to 2 | 9, 8, 7 |
| Reverse the first 2 | 0 to 1 | 8, 9, 7 |
| Reverse the rest | 2 to 2 | 8, 9, 7 |

The three reversals swap at most about `n` pairs of values in total, so the work is linear: O(n) time, O(1) space.
