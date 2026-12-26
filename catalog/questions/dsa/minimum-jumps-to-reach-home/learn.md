## Pattern

Breadth-first search over states, where a state is the spot plus one fact about the last jump.

## Key insight

After a backward jump the bug can only go forward, so the spot alone doesn't say what it may do next. The spot and whether the last jump went backward do. Take each such pair once, and the first time home is taken gives the fewest jumps.

## Questions that lead there

1. Show `question`. From one spot, which jumps can the bug make, and what can stop each one?
2. Every jump costs one. How would you find the fewest jumps if backward jumps were always allowed?
3. Now add the rule about backward jumps, and still take each spot once. Show `once-per-spot`, then step through it. What happens to the second arrival at spot 5?
4. Two bugs stand on spot 5, one came forward and one came backward. Can they do the same things next?
5. So what do we have to remember besides the spot? How many states is that for each spot?
6. Show `twice-per-spot`, then step through it. Which arrival at spot 5 gets home?
7. Why can we skip a second arrival at the same state?
8. The bug passed home on the way. How far up the line does the search have to go?

## Traps

- **Two backward jumps in a row.** Ask: "After one backward jump, what is the bug allowed to do next?" Let them run `back-twice-trap`.
- **One mark for each spot.** With the forward jump tried first, the arrival that could jump back is thrown away. Let them run `both-arrivals-trap`.
- **Forbidden spots on backward jumps.** Ask whether a backward landing on a forbidden spot is any different. Let them run `back-onto-forbidden-trap`.
- **Stopping the search at home.** Ask whether the best route ever passes home. Let them run `overshoot-detour-trap`.

## Prerequisites

- Breadth-first search with a queue, and marking what was already reached.
- Why the first arrival is the cheapest when every move costs one.
