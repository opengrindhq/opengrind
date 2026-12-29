## Pattern

Group the values that can go together by a key they share, here the remainder, and count each group.

## Key insight

A jump of `space` never changes the remainder after dividing by `space`. So a machine stays in one group, and only the group's smallest value destroys all of it. The answer is the smallest value in any largest group.

## Questions that lead there

1. Show `question`. With a step of 3, what does a seed of 6 destroy? What about a seed of 9?
2. How would you find the best seed with no cleverness at all? Show `every-seed`, then step through it.
3. How many checks is that for 100,000 targets?
4. Seeds 7, 4 and 1 share a path. What do their numbers have in common?
5. Cut the number line into rows of 3. Where would a jump of 3 land? Show `fold` to check.
6. Can a machine ever leave its column? So what is the most a seed can destroy?
7. How would you count every column in one pass? Show `count-columns`, then step through it.
8. Which seed in a column destroys the whole column, and why only that one?
9. Two columns tie for the largest. Which seed do you return? Show `smallest-top`, then step through it.
10. What does the map cost when every target leaves a different remainder?

## Traps

- **Returning the first target met in a largest group.** Ask: "What stands below that seed, and does the machine ever go there?" Let them run `one-chain-listed-high`.
- **Looking at only one largest group.** Ask: "What if another group is just as big?" Let them run `example-2`.
- **Returning the smallest target of all.** Ask: "How many does that one destroy?" Let them run `example-1`.
- **Counting different values instead of targets.** Ask: "Two targets stand on the same spot. How many are destroyed there?" Let them run `shared-spot`.

## Prerequisites

- What a remainder is, and the `%` operator.
- Counting with a dictionary or map, and what a lookup costs.
