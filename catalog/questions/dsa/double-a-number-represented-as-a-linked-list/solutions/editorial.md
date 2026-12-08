## Build from the last digit

Doubling starts at the least significant digit, which is the last node. Its double may be ten or more. The tens part, the carry, moves one place to the left and is added to the next digit's double.

So copy the digits into a list, then walk it from the last digit to the first. For each digit, write the ones part of `2 × digit + carry` as a new node in front of the result, and keep the tens part as the carry. If a carry is left after the first digit, add one more node in front.

This is correct and linear in time. It keeps every digit in a list, so the memory is O(n).

## Reverse, double, reverse

The same walk works without the copy. Reverse the list first, so the last digit is at the front and the walk goes from the least significant digit to the most significant one. Double each node in place, passing the carry along. If a carry is left at the end, it is the new most significant digit, so attach it at the tail of the reversed list. Then reverse the whole list back, which puts the carry node at the head.

Walk through example 1, `246`:

| Reversed node | Digit × 2 + carry | Written digit | Carry |
|---|---|---|---|
| 6 | 12 + 0 | 2 | 1 |
| 4 | 8 + 1 | 9 | 0 |
| 2 | 4 + 0 | 4 | 0 |

The written digits in order are 2, 9, 4. Reverse them back and the list reads 4, 9, 2, which is 492. No carry is left, so no node is added.

Cost: O(n) time for the passes. O(1) extra space, since only pointers move.
