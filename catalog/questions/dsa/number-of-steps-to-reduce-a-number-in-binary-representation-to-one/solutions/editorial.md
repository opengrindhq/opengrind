## Simulate on the number

Read the string as a binary number, then apply the rules one step at a time: halve an even number, add 1 to an odd one, and count the steps until the number is 1. Each step is correct, so the count is correct.

Each step works on the whole number, which takes time proportional to the number of digits. The number of steps is about twice the number of digits, so the total is O(n²) bit operations. At 500 digits that is fast enough. Say so in the interview, and then improve it.

## Scan the digits from the right

Adding 1 to an odd number only changes the digits it reaches: trailing ones turn to zeros and the first zero turns to one. So the cost of each digit depends only on the digit and on whether a carry came from the right. The number never needs to be built.

Go from the last digit to the second, with a carry that starts at 0:

- A digit that is 0 with no carry is even: one halving.
- A digit that is 1 with no carry is odd: add 1 and halve, two steps, and the carry is now 1.
- A digit that is 1 with a carry is 2, which is even: one halving, and the carry stays 1.
- A 0 with a carry is 1, which is odd: two steps, and the carry is 1.

At the leading digit, a carry left over means the number is 2 there, which needs one more halving.

On the second example, `s = "1011"` (eleven):

| Digit | Carry in | Value | Steps | Carry out |
|---|---|---|---|---|
| 1 (last) | 0 | 1, odd | 2 | 1 |
| 1 | 1 | 2, even | 1 | 1 |
| 0 | 1 | 1, odd | 2 | 1 |
| 1 (leading) | 1 | 2, even | 1 (final carry) | 0 |

The total is 2 + 1 + 2 + 1 = 6.

The loop reads each digit once, so this is O(n) time and O(1) space.
