## Pattern

Grouped knapsack: join the groups one at a time, choosing how many items to take from each.

## Key insight

A pile only gives coins from its top down, so the only choice at a pile is how many. For the piles still to come, only the number of coins taken so far matters. So keep the best total for each number of coins, and join one pile at a time.

## Questions that lead there

1. Show `question`. Which two coins would you take? What does taking the largest top coin each time give?
2. If you take t coins from one pile, which coins are they? So what is there to choose at each pile?
3. How would you find the best mix with no cleverness at all? Show `every-count`, then step through it. What does each line choose?
4. Which question comes up twice in the tree? Do the coins already taken change its answer?
5. So what is worth remembering about the piles already done? What would one box hold?
6. Show `pile-by-pile`, then step through it. For each step, what does this pile give, and what do the piles before add?
7. When does a box keep its old value? What does keeping it mean for this pile?
8. Why must we read from the top row, and not from the row we are filling?
9. Why is "at most j coins" safe when the question asks for exactly k?

## Traps

- **Largest top coin first.** Ask: "Can taking a small top coin free a larger one?" Let them run `greedy-trap`.
- **Any coin, not only the top.** Ask whether a buried coin can be taken before the ones above it. Let them run `top-only-trap`.
- **Filling the row in place.** Reading from the row being filled can use one pile twice. Let them run `single-stack`.
- **More coins than the pile has.** Ask what happens when j is larger than this pile. Let them run `take-all`.
- **Best average first.** Ask whether the run with the best average can leave a poor coin for the last pick. Let them run `average-trap`.

## Prerequisites

- Running totals of a list, also called prefix sums.
- Recursion that tries every choice.
- Filling a row of answers from the row before it.
