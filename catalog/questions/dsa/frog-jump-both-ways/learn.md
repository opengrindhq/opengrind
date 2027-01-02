## Pattern

Greedy: find a cost no plan can avoid, then show a simple plan that costs no more.

## Key insight

Of any three neighbouring stones, only one trip can land on the middle one. The other must jump over it, so the cost is at least the distance between the two outer stones. Giving the stones to the two trips in turn makes no longer jump.

## Questions that lead there

1. Show `question`. Which jumps does the frog make if it lands on every stone on the way out? What is left for the way back?
2. Think of two paths, one out and one back. If neither path uses a stone, does adding it to one of them ever hurt?
3. So every middle stone goes to one path. How would you find the best way with no cleverness? Show `every-split`, then step through it.
4. What happens to the number of ways when one more stone is added?
5. Show `middle-stone`, its three neighbours only. How many of the two trips can land on the orange stone?
6. What must the other trip do there, and what is its shortest possible jump? Now show the jump.
7. That gives a cost no trip can go below. Can you share the stones so that no jump is longer?
8. Show `two-back`, then step through it. Which trip makes each jump?
9. Does the code need to build the two trips? What does it need?
10. What is the answer when there are only two stones?

## Traps

- **Taking the largest gap between neighbours.** Ask: "The frog crosses that gap twice. Can both crossings use the same two stones?" Let them run `skip-over-a-stone`.
- **Landing on every stone on the way out.** Ask what is left for the way back. Let them run `example-1`.
- **Forgetting two stones.** If the longest jump starts at 0, the loop never runs and the answer stays 0. Let them run `min-size-two-stones`.
- **Stopping one stone early.** The last stone has a stone two places before it too. Ask which stone the loop must end on, then let them run `mixed-short`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the largest value seen so far.
