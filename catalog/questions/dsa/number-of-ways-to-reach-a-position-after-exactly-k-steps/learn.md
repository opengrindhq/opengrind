## Pattern

Counting walks: first with a table of counts, one row for each step (dynamic programming), then directly, by choosing which steps go towards the end (combinatorics).

## Key insight

The finish depends only on how many steps go towards the end, not on their order. The distance fixes that number, so the answer is the number of ways to choose their places among the k steps.

## Questions that lead there

1. Show `question`. The walk drawn there takes five steps. Can you give another one that also counts?
2. How many walks of k steps are there in all? Could you list them for 1,000 steps?
3. Two walks stand on the same position after three steps. Is there any difference in what they can do next?
4. Show `position-counts`, then step through it. Which two cells does the green cell add? Why is it empty after two steps?
5. Which numbers of steps could never finish one position away? What does that say about the blank cells?
6. Show `finishes` up to the splits. Turn one away-step into a towards-step. How far does the finish move?
7. Which split finishes on the end? Now show the match. How would you find it from k and the distance, without a list?
8. Every walk we count has three towards-steps. So what makes two of them different?
9. Place the three one at a time. How many placements is that? Show `same-walk`: why is that number too big?
10. Show `place-steps`, then step through it. What do we divide by, and why?
11. The placements are kept as a remainder. Can you still divide them? What do you do instead?

## Traps

- **Leaving out the odd check.** Ask whether four steps can finish three positions away. Let them run `parity-miss`.
- **Dividing a remainder the plain way.** Ask whether the remainder of the placements still divides by the orders. Let them run `many-steps-short-gap`.
- **Taking the distance as the number of towards-steps.** Ask who makes up for each step away. Let them run `example-3`.
- **Reading outside the table.** Ask how far eight steps can go, and which column an end nine away would need. Let them run `too-far`.

## Prerequisites

- Loops, and a table with rows and columns.
- Remainders, and why sums and products can be reduced as you go.
- Choosing places: how many ways there are to pick 2 places out of 4.
