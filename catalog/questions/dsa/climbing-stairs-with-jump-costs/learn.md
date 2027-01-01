## Pattern

Dynamic programming over the stairs, with one extra fact in each state: whether the last jump was long.

## Key insight

A long jump may only start from the ground or from a stair reached by a 1-step jump. So each stair needs two costs, one for each kind of last jump.

## Questions that lead there

1. Show `question`. Name one climb that is allowed and one that isn't.
2. You are on a stair. What must you know to say which jumps may come next?
3. How would you find the cheapest climb with no cleverness? Show `climbs`, then step through it.
4. Which stair was worked out more than once? Did its answer change?
5. Suppose we write down one number for each stair, its least cost. Show `one-cost` and step to the end. What went wrong?
6. What did the number for stair 2 leave out?
7. How many numbers for each stair would be enough, and what does each one mean?
8. Which of them may a 1-step jump start from? Which may a long jump start from?
9. Show `two-costs`, then step through it. Why does no arrow run from the lower row to the lower row?
10. Which row should the ground be in, and why?

## Traps

- **One cost for each stair.** Ask: "How did you get to that stair?" Let them run `back-to-back-trap`.
- **One cost and a note of how it was reached.** Ask: "Could the dearer way to a stair be the better one to go on from?" Let them run `long-cheap`.
- **No long jump from the ground.** Ask what the first jump may be. Let them run `example-3`.
- **Overshooting the top.** Ask where the last jump must land. Let them run `single-stair`.
- **Returning only one of the two costs.** Ask how a climb may end. Let them run `short-cheap` if they return the long one, and `example-1` if they return the other.

## Prerequisites

- Arrays and a single pass over them.
- Recursion, and seeing the same call come up twice.
