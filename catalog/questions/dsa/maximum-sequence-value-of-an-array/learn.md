## Pattern

Dynamic programming over OR values, once from each end, and then every cut between the two halves.

## Key insight

The value of a pick depends only on the ORs of its two halves. Numbers below 128 can make at most 128 different ORs. So for each side of each cut, remember which ORs can be made, not how.

## Questions that lead there

1. Show `question`. With k = 2, pick 2, 3, 1 and 5. What is the OR of each half? What is the XOR of the two?
2. How would you find the best pick with no cleverness? Roughly how many picks is that for 400 numbers and k = 3?
3. Where can the first half end, and where can the second half start? What if somebody told you the cut between them?
4. With the cut fixed, does the choice on the left limit the choice on the right?
5. Two different choices on the left have the same OR. Does it matter which one we use?
6. Every number is below 128. How many different ORs can there be?
7. A new number arrives. We know which ORs one number can make so far. Which ORs can two numbers make now?
8. Show `reach`, then step through it. Before each step from the left, ask which cells of the last row will change.
9. Why do we read the numbers a second time, from the right end?
10. Show `cuts`, then step through it. At the cut after the 3, ask which of the three left ORs will win before you step on.
11. Could we save only the largest OR for each side? Show `largest-only`, then step through it. Which number was thrown away too early?

## Traps

- **Keeping only the largest OR on each side.** Ask: "Does a bigger OR always give a bigger XOR?" Let them run `xor-not-or`: this gives 2, and the answer is 3.
- **Updating the counts upward, from 1 to k.** The same number is then taken twice. Let them run `five-numbers`: this gives 7, and the answer is 6.
- **Allowing fewer than k numbers in a half.** Ask how many numbers each half must have. Let them run `example-3`: this gives 15, and the answer is 14.
- **Letting both sides use the number at the cut.** The index into the right side is one too large. Let them run `full-length-half`: this gives 96, and the answer is 32.
- **Cutting only in the middle of the array.** Ask whether the halves of the pick must sit in the halves of the array. Let them run `example-1`: this gives 5, and the answer is 7.

## Prerequisites

- Bitwise OR and XOR, and how a number looks in binary.
- Filling a row from the row above it, as in choosing numbers that reach a given sum.
