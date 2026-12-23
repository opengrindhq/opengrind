## Pattern

Take the largest item again and again from a pile that changes after each take. Use a max-heap.

## Key insight

Each turn needs only the two heaviest stones, and at most one stone goes back. A max-heap always has its heaviest stone on top, so the rest never have to be sorted.

## Questions that lead there

1. Show `question`. Which two stones meet first, and what is left of them?
2. That leftover goes back on the pile. Which two stones meet next?
3. How would you find the pair every turn with no cleverness at all? Show `sort-again`, then step through it.
4. Compare one row with the next. How many stones left, and how many are new?
5. So how much of each new sort is work we had already done?
6. What does a turn need to know about the stones it doesn't take?
7. What would you want a pile to do for you, then? Show `heaviest-on-top` at its start. Is that heap sorted?
8. Step through it. Before each step, ask which two stones come out and whether the leftover goes to the front.
9. How many turns can `n` stones take, and what does each turn cost?

## Traps

- **Smashing the two lightest stones.** Ask: "Which two stones does the rule name?" Let them run `small-pair-trap`.
- **Losing the leftover after an unequal smash.** Ask: "What is still on the pile now?" Let them run `unequal-pair`.
- **Reading the top of an empty heap.** Ask what is left of two equal stones. Let them run `equal-pair`.
- **A heap with the lightest on top.** Ask which end their language's heap gives back first.

## Prerequisites

- Sorting a list and reading its ends.
- What a heap does: it gives back its top item, and takes in a new one, in O(log n) time.
