## Pattern

Breadth-first search over the indices of a list, where a hash map from each value to its indices finds the far jumps.

## Key insight

Every jump costs one, so searching in rounds reaches each index by the fewest jumps. The first index taken with a value puts its whole group at most one jump further on, so each group is read once and dropped.

## Questions that lead there

1. Show `question`. From the blue index, which cells can one jump land on, and why?
2. What about always jumping as far as you can? Show `farthest`, then step through it. What did the rule jump over?
3. Every jump costs the same. So which indices should you look at first, and which after those?
4. The first time you reach an index that way, could a later route to it be shorter?
5. How would you find every index with the same value without scanning the whole list?
6. Show `rescan`, then step through it. What do indices 3 and 6 get from reading their group?
7. With 50,000 equal values, how many reads is that?
8. Index 0 read the group at 0 jumps. Taken from any later index, could a member of that group cost less?
9. So what can you do with a group once it has been read? Show `once`, then step through it.
10. Why is the answer settled as soon as the last index turns up in a round?

## Traps

- **Always jumping as far as possible.** Ask what lies between the two ends of the jump. Let them run `greedy-trap`.
- **Dropping the step to the left.** Ask when going back could help. Let them run `step-back-trap`.
- **Looking for the last index only when a jump lands on it.** Ask what happens when no jump is needed. Let them run `single-cell`.
- **Reading a group again for every index in it.** The answer stays right, but the time grows with the square of the group. Let them run `all-equal-long`.

## Prerequisites

- A queue, where the first in is the first out.
- Breadth-first search, and why it finds the fewest steps.
- A hash map from a key to a list.
