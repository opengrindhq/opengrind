## Pattern

A monotonic stack. Leaves wait on it, largest at the bottom, until the nearest leaf at least as large is known on both sides.

## Key insight

After a join, the smaller of its two largest leaves never counts again. So every leaf but the largest is used up once, by a leaf at least as large. The least it can pay is itself times the smaller of the nearest such leaves on its two sides. One tree lets every leaf pay its least price, so that tree is the cheapest.

## Questions that lead there

1. Show `question`. What does each join cost, and what does the whole tree cost?
2. Which other trees keep the leaves in this order? What do they all have at the root?
3. How would you find the best split with no cleverness at all? Show `every-split`, then step through it.
4. At the last step, which ranges were asked for more than once? How many different ranges can `n` leaves have?
5. Which ranges can you solve first? Show `ranges`, then step through it. Before each step, ask which two cells will be read.
6. Now look at one leaf, not the whole tree. When two groups are joined, which of the two largest leaves can still count later?
7. How many times is each leaf used up, then?
8. Show `least-price` with only the leaves. Who could use up the 6? Step once. What is the least the 6 can pay? Step to the end.
9. Reading from left to right, when do you know both neighbours of a leaf? Where can it wait until then?
10. Show `stack-walk`, then step through it. Before each pop, ask which of the two neighbours the leaf will pay.
11. What is left on the stack when no more leaves arrive, and what does each of those pay?

## Traps

- **Joining the smallest leaf to its right neighbour.** Ask: "What if the left one is smaller?" Let them run `right-trap`.
- **Joining the leaves from left to right.** Ask: "Which leaf does each new one pay, and was there a smaller one beside it?" Let them run `left-trap`.
- **Forgetting the leaves still on the stack at the end.** Ask: "What if every leaf is smaller than the one before it?" Let them run `falling-six`.

## Prerequisites

- Binary trees, and the difference between a leaf and a node with children.
- A stack: push, pop, and look at the top.
- Filling a table from small cases to large ones.
