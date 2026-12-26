## Pattern

Reduce the array to its XOR, then count the places where that total and the target disagree.

## Key insight

One flip changes exactly one place of the array's total, and we can pick which place. So every place where the total and k disagree costs one flip, and nothing else costs anything.

## Questions that lead there

1. Show `question`. What do the three elements XOR to, and what should they XOR to?
2. Look down one column of bits. When does the total have a 1 there?
3. Flip one bit of one element. What happens to the total? Show `flips`, then step through its first flip.
4. Does it matter which element you flip? What about a zero in front of a small element? Step through the other two flips.
5. Can one flip ever fix two places?
6. So how would you count the flips without making any? Show `each-place`, then step through it.
7. Two elements have a 1 in the 4s place. Why does the total have a 0 there?
8. How many places do you need for values up to 1,000,000?
9. That reads the array once per place. Which single operation marks every place where two numbers disagree?
10. What happens if you start from k and XOR in each element? Show `one-pass`, then step through it.
11. What is left to do with the last `diff`?

## Traps

- **Ignoring the array.** Ask: "If the total is already k, what should the answer be?" Let them run `already-equal`.
- **Assuming one flip is enough.** Ask: "How many places can one flip change?" Let them run `two-bits-off`.
- **Aiming at zero.** Ask: "What should the total become?" Let them run `popcount-of-xor-not-x`.
- **Stopping at the top bit of the largest element.** Ask what happens when k is larger than every element. Let them run `zeros-to-top`.
- **Comparing the count of 1s with k's bit.** Only odd or even matters. Ask what two 1s in one place do to the total. Let them run `zero-target`.

## Prerequisites

- Writing a number in binary, and what each place is worth.
- XOR of two bits, and that a number XORed with itself is 0.
- Reading one bit of a number with a shift and `& 1`.
