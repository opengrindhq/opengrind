## Pattern

Greedy: always fill from the two kinds with the most cups left. Then count the answer directly from two limits.

## Key insight

A second fills at most one cup of a kind, and at most two cups in all. Each rule sets a limit on the time. The answer is the larger limit, because filling from the two largest kinds always reaches it.

## Questions that lead there

1. Show `question`. What can one second do, and what can it never do?
2. With two cups of each kind, what happens if you pair cold with warm until both run out?
3. Which two kinds should you fill from, so that no kind is left with a pile at the end?
4. Show `by-second`, then step through it. Before each step, ask which two kinds go next.
5. Why did the last cup need a second of its own?
6. Could you know the answer without filling any cups? Show `two-limits` at its start.
7. How many seconds does the biggest kind need, even if nothing else is there? Take one step.
8. How many seconds do all the cups need, at two a second? What if the total is odd? Take one step.
9. Which of the two numbers is the answer, and why can't we do better? Take the last step.
10. What changes when one kind has more cups than the other two together? Show `one-big-kind`, then step through it.
11. Why does filling from the two largest kinds always reach the larger limit?

## Traps

- **Pairing cold with warm first, whatever the amounts.** The hot cups are left to be filled one at a time. Let them run `example-1`.
- **Choosing the pair once and keeping it until both run out.** Ask what is left at the end. Let them run `balanced-four`.
- **Using only the total.** Ask: "Can two cold cups be filled in the same second?" Let them run `one-kind-dominates`.
- **Using only the biggest amount.** Ask how many cups one second can fill. Let them run `balanced-four`.
- **Rounding down.** Ask what happens to the odd cup. Let them run `small-trio`.

## Prerequisites

- Finding the largest value and the sum of a short list.
- Whole-number division, and rounding up.
