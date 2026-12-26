## Pattern

A running maximum, used twice: one pass that carries the largest number so far and the largest difference so far.

## Key insight

Every pair before a third number is multiplied by that same positive number, so only the pair with the largest difference matters. That difference can be carried along the list, because the best first number for any second number is the largest one before it.

## Questions that lead there

1. Show `question`. What would you like the first, second and third numbers to look like?
2. How would you find the best triplet with no cleverness at all? Show `every-triplet`, then step through it.
3. How many triplets is that for 100,000 numbers?
4. Fix the third number. What happens to every pair before it? Show `same-third`, the differences and then the products.
5. So which pair wins, and why would this fail if the third number could be negative? Now show the largest difference.
6. Fix the second number instead. Which number before it should go first?
7. What two things should you carry as you walk the list?
8. When you reach a new number, what do you do with it first? Show `one-walk`, then step through it.
9. In that walk, 9 becomes the largest number. Why is the pair 6 − 4 still kept?

## Traps

- **Pairing only neighbours.** Ask: "Must the second number sit right before the third?" Let them run `adjacent-trap`.
- **Forgetting the floor at zero.** Ask: "What should the answer be when every triplet is negative?" Let them run `all-negative`.
- **Updating the difference before scoring.** Ask: "Could one number now be both the second and the third?" Let them run `decreasing-three`.
- **Subtracting the smallest number so far from the largest.** Ask: "Which of those two came first in the list?" Let them run `no-answer`.
- **Taking the largest difference in the whole list.** Ask: "What is left to multiply it by?" Let them run `late-low-trap`.
- **Using 32-bit integers in C++ or Java.** Ask: "How large can a million times a million get?" Let them run `big-first`.

## Prerequisites

- Walking a list while keeping the largest value seen.
- Reading a rule about positions, such as i before j before k.
