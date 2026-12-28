## Pattern

Try every permutation of a tiny input, with a greedy join inside each one: every string overlaps what came before as much as it can.

## Key insight

Once the order of the strings is fixed, the largest overlap at each join gives the shortest result. So only the order is left to choose, and three strings have six orders. Trying them all is cheap.

## Questions that lead there

1. Show `question`. Why is the answer shorter than the three strings written one after another?
2. Take two strings, one after the other. How would you find the most letters they can share?
3. Why try the biggest overlap first? Show `given-order`, then step through the first join.
4. Step through the second join. Each join did its best, so why is the result too long?
5. What is left to choose, once the order is fixed? How many orders are there?
6. Show `every-order`, then step through it. Which row wins, and why?
7. Stop at the row where the third string adds nothing. Where was it already?
8. What if one string sits in the middle of another? Would comparing ends and starts find it?
9. Show `equal-lengths`, then step through it. What decides between two results of the same length?
10. How much work is one join for strings of length L? How many joins are there?

## Traps

- **Joining only in the order given.** Ask: "Would another order share more letters?" Let them run `example-2`.
- **Forgetting that one string can sit inside another.** Ask: "Where in the longer string is the short one?" Let them run `example-4`.
- **Keeping the first shortest result.** Ask what the question says about equal lengths. Let them run `tie-pairs`.
- **Comparing by the alphabet before the length.** Ask which rule comes first. Let them run `order-trap`.
- **Stopping at the smallest overlap.** Ask how many letters abab and babc can share. One is not the most: they share three.

## Prerequisites

- Taking the start or the end of a string, and comparing the two.
- Checking whether one string contains another.
- Comparing two strings of the same length in alphabetical order.
