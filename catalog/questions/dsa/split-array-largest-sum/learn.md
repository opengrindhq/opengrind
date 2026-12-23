## Pattern

Binary search on the answer: guess the largest sum allowed, check the guess with one greedy walk, and rule out every guess on one side of it.

## Key insight

If a cap works, every larger cap works too, because the same parts still fit. So the caps split once, into too small and large enough, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Cut the row anywhere you like. What is the score of your cut?
2. The last part has to start somewhere. If it starts at the 6, what do you still need to know about the numbers before it?
3. So how would you find the best score with no cleverness? Show `every-last-part`, then step through it. How many starts is that for 1000 numbers and 50 parts?
4. Turn it round. Suppose no part may go over a cap of 5. How would you cut 3, 2, 5, 1 to use as few parts as you can? Show `fill-parts`, then step through it.
5. Why does closing a part early never help?
6. In `example-3`, a cap of 9 needs only 2 parts, and we were asked for 3. Is that a problem?
7. What is the smallest cap worth trying? How would you find the answer from there? Show `each-cap`, then step through it.
8. A cap of 12 works. What do you know about 13, without checking it?
9. So which cap would you check first? Show `halve-caps`, then step through it.
10. When `mid` works, why does `hi` move onto `mid` and not below it?

## Traps

- **Starting the cap at the average share.** Ask: "Can one number be bigger than the average share?" Let them run `average-trap`.
- **Closing each part at the average share.** Ask how heavy the last part gets when the earlier ones stop early. Let them run `average-greedy-trap`.
- **Forgetting the one big number.** Ask what the largest part must be at least. Let them run `big-spike`.
- **Asking the check for exactly k parts.** Ask what to do when a cap needs fewer. Let them run `example-3`, where the answer 9 fills only 2 of the 3 parts.

## Prerequisites

- A running sum over an array.
- Binary search on a sorted list.
