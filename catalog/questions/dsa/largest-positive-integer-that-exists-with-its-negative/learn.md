## Pattern

Put every value in a set, then walk the list and look up each positive value's opposite.

## Key insight

Only one value can be the opposite of `x`, and that is `-x`. So nothing has to be searched for: a set says in about one step whether `-x` is in the list. The answer is the largest positive value that gets a yes.

## Questions that lead there

1. Show `question`. Which values have their opposite in the list?
2. How would you find the answer with no cleverness at all?
3. With 1,000 values, about how many comparisons could that take?
4. Take one value, the 3. Which values could be its opposite?
5. What could you build once from the list that says at once whether it holds a value?
6. Show `lookup`, then step through it. When the set doesn't have -3, which cells does that settle?
7. The -6 asks nothing. How does it still help find the answer?
8. The set says yes to 6, but not which cell matched. Why is that enough?
9. Show `keep-largest`, then step through it. The 4 matches first. Why not stop there?
10. What should `best` start at, so that a list with no match gives the right answer? Show `zero-start`.

## Traps

- **Stopping at the first match.** Ask: "Could a larger value still come?" Let them run `first-pair-trap`.
- **Starting the best value at 0.** Ask: "What comes back when nothing matches?" Let them run `no-pair-trap`.
- **Looking only at values already passed.** This happens when the set is filled during the walk and only positive values ask. Ask: "What if the opposite comes later in the list?" Let them run `example-1`.

## Prerequisites

- Lists, and a single pass over one.
- What a set is, and that checking whether it holds a value is quick.
