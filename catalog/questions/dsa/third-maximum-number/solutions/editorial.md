## Sort the distinct values

Remove repeats by putting the values in a set. Sort what is left from largest to smallest. If there are at least three values, the third one is the answer. If not, the largest one is.

This is correct and short to write. Sorting takes O(n log n) time, and the set takes O(n) space.

## Keep the three best in one pass

The question only ever needs three values, so there is no need to sort. Walk the list once and hold the three largest distinct values seen so far, in order. For each number:

- If it is already one of the three, it is a repeat. Skip it.
- If it beats the largest, push the other two down one slot.
- If it beats the second or third, slot it in and push the smaller ones down.

At the end, the third slot is the answer. If it was never filled, the largest one is.

Here is the walk through `nums = [4, 11, 4, 7, 2]`:

| Number | Held (largest first) | Action |
|---|---|---|
| 4 | 4 | first value |
| 11 | 11, 4 | beats the largest |
| 4 | 11, 4 | repeat, skipped |
| 7 | 11, 7, 4 | slots in the middle |
| 2 | 11, 7, 4 | too small, nothing changes |

The third slot holds 4, so the answer is 4.

The time is O(n), since each number is handled once, and the space is O(1). Use a sentinel that no input can equal for an empty slot, since the smallest allowed value is a real input.
