## Pattern

A sequence where each value is built from the values just before it, so the work can be done in order without remembering everything.

## Key insight

Each value depends only on the two before it. Walking forward and keeping just those two values gives the answer without a recursion that repeats itself.

## Questions that lead there

1. What does the value at position two depend on? What about position five?
2. If you worked out position five by recursing, how many times would position two be worked out?
3. Which values do you actually need to keep as you move forward?
4. After `n` steps, which of your two values is the answer?
5. What should position zero hold, and where does that come from in the definition?

## Traps

- **Starting the sequence in the wrong place.** Ask what position zero holds in the definition. Let them run `zero-position`.
- **Returning the wrong value of the pair.** Ask which of the two kept values holds the answer after n steps. Returning the second one is one position too far, and fails `position-six`.

## Prerequisites

- Simple loops over integers.
- Recursion and its base cases.
- Why a value worked out once can be reused.
