## Pattern

Build the answer from the part that decides it. Half of a palindrome's digits fix the rest, so work on those digits and copy them back.

## Key insight

Each left half, middle digit included, makes one palindrome, and a larger left half makes a larger palindrome. So the next palindrome down has the left half minus one. If that would start with a zero, no smaller palindrome has as many digits, and the answer is all nines, one digit shorter.

## Questions that lead there

1. Show `question`. How would you find the answer with no cleverness at all? About how many steps does that take from 12321?
2. What happens to that count when the number has 10,000 digits?
3. In a five-digit palindrome, how many digits can you choose freely? What do they fix?
4. Show `order` with its first group only. These are in order. How could we be sure none is missing?
5. Add the left halves. What do you notice about them? Which left half does the answer have, and why?
6. Show `lower`, then step through it. Why isn't the middle digit copied?
7. Now the middle digit is 0. How do you take one from 120 on paper? Show `borrow`, then step through it.
8. How do we know the borrowing always ends inside the left half?
9. Take one from the left half of 101. What is wrong with the result? Show `shorter`, then step through it.
10. Why is all nines the right answer there? And what should the input 1 give?

## Traps

- **Changing only the middle digit.** Ask: "What if the middle digit is 0?" Let them run `middle-borrow-trap`.
- **Leaving a zero in front.** Ask: "Can a number start with 0?" Let them run `leading-zero-trap`.
- **Copying the middle digit.** Ask: "With five digits, which one has no partner?" Let them run `example-1`.
- **Forgetting the input 1.** Ask: "How long is a string of nines that is one digit shorter than the input?" Let them run `example-3`.

## Prerequisites

- Reading, slicing and reversing a string.
- Subtracting one on paper, borrowing from the digit on the left.
