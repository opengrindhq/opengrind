## Pattern

Group the numbers by a key, here the digit sum, and keep only the best two in each group.

## Key insight

Two numbers can pair only when their digit sums match. Inside one digit sum's group every pair counts, so the best total uses the two largest numbers. Once a group holds two numbers at least as large as a third, the third is never needed.

## Questions that lead there

1. Show `question`. What are the digit sums of 12 and 21? Can those two pair?
2. How would you find the best total with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 numbers?
4. Take the number 12 in that picture. Of all the numbers it can pair with, which one gives the best total?
5. Which order would let you meet that partner first? Show `largest-first`, then step through it.
6. In the original order, a group already holds 30 and 12, and then 3 arrives. Could 3 ever be in the best pair?
7. Then 21 arrives. Which of the three numbers can you forget, and why is that safe?
8. So how many numbers must you remember for each digit sum? Show `keep-two`, then step through it.
9. The 40 is the largest number in the list. Why is it not in the answer?

## Traps

- **Keeping only the first number for each sum.** Ask: "Is the first number you met always the largest?" Let them run `first-seen-trap`.
- **Keeping the latest two numbers instead of the largest two.** Ask: "Which of the three can never help again?" Let them run `example-4`.
- **Looking only at the two largest numbers in the list.** Ask what happens when those two have different digit sums. Let them run `top-two-trap`.
- **Pairing a number with itself.** Ask: "Has this number joined its group before you look for its partner?" Let them run `lone-number`.
- **Starting the best total at 0.** Ask what to return when no two numbers share a digit sum. Let them run `two-different`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
- Working out a digit sum by dividing by 10 and taking remainders.
