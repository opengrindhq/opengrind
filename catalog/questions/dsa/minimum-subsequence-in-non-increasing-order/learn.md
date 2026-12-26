## Pattern

Greedy: sort the numbers, keep the largest one left, and stop at the first win.

## Key insight

Among all picks of one size, the largest numbers have the largest sum. If they don't win, no other pick of that size can. So one test settles each size, and the first size that wins is the smallest.

## Questions that lead there

1. Show `question`. If you keep only the 6, what is the rest, and does the pick win?
2. How many different picks does a list of 20 numbers have? Could you try them all for 500?
3. Suppose you may keep only one number. Which one has the best chance? Show `every-pick`, and step to the crosses.
4. If that number fails, do you need to test the other four? Why not?
5. Now keep two. Step on through `every-pick`. Two pairs win, so which one do you return?
6. What do the best single number and the best pair have in common? What would the best three be?
7. So in what order should you keep the numbers, and what do you compare after each one?
8. Show `keep-adding`, then step through it. After the second step the two sums are equal. Do you stop?
9. How do you know the walk always reaches a win?

## Traps

- **Stopping on a tie.** Ask: "The kept sum equals the rest. Read the rule again: is that a win?" Let them run `tie-split`.
- **Keeping the larger half of the list.** Ask: "Does the length of the list tell you how many numbers you need?" Let them run `one-giant`, where half is too many. Then try `all-equal-fives`, where half is too few.
- **Returning the numbers in list order.** Ask: "Which number should come first in the answer?" Let them run `typical-seven`.

## Prerequisites

- Sorting a list with the largest number first.
- Adding to a sum while walking a list.
