## Pattern

Simulation with a stack: act out the placements in order, and remove the top value whenever it is the one wanted next.

## Key insight

When the top value is the one wanted next, remove it now. Every value still to come has to leave after it, so placing one first can only get in the way. When the top is not the one wanted, nothing may leave.

## Questions that lead there

1. Show `question`. At any moment, which moves are possible?
2. Which value can leave the stack next?
3. Say 7 is on the stack and `popped` wants 3 first. Can 7 leave? What must we do?
4. Now 3 is on top and `popped` wants 3. What would we gain by placing another value first? Show `walk`, then step through it up to the first removal.
5. After 9 leaves, what should we look at before placing 5? Step through the rest of `walk`, then show `one-check`, where the code doesn't look.
6. What must be true at the end for the answer to be `true`?
7. Now `popped` wants 9, then 7, then 3. What lies on top of 7 when 9 has left? Show `stuck`, then step through it.
8. The loop has a second loop inside. How many times can one value be placed, and how many times removed?

## Traps

- **Removing only once per placement.** Ask whether the value uncovered by a removal could be wanted next. Let them run `trap-one-pop`.
- **Reading the two lists side by side, with no stack.** Ask whether a value can wait underneath while later values come and go. Let them run `trap-subsequence`.
- **Looking at the top of an empty stack.** Ask what is on top after the last value leaves. Let them run `lone-zero`.

## Prerequisites

- Arrays and a single pass over them.
- A stack: a pile where you add and remove only at the top.
