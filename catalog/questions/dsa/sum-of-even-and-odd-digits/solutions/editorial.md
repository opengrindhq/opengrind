## Split digit by digit

The parity of a digit depends only on its value. So you don't need the whole number at once: you can take the digits one at a time and sort each into the even or odd total.

Take the last digit with the remainder of division by 10. Test it with `digit % 2`: if it is 0, add it to the even sum, otherwise add it to the odd sum. Then drop that digit with integer division by 10. Stop when nothing is left. Zero is handled the same way: it adds 0 to the even sum.

On the first example, `n = 4827`:

| Step | Digit | Parity | Even sum | Odd sum | n left |
|---|---|---|---|---|---|
| 1 | 7 | odd | 0 | 7 | 482 |
| 2 | 2 | even | 2 | 7 | 48 |
| 3 | 8 | even | 10 | 7 | 4 |
| 4 | 4 | even | 14 | 7 | 0 |

The answer is `[14, 7]`.

An integer up to `10^9` has at most ten digits, so the loop runs at most ten times: `O(log n)` time for the digit count, `O(1)` space. Converting the number to a string also works, and is just as fast at this size.
