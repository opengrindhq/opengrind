You are given `nums`, a permutation of the integers from 1 to n. Feed its values one at a time, in order, into a search tree that starts with no nodes, where each value goes left or right of the nodes already placed.

Consider every rearrangement of those same values. Some rearrangements, fed through the same process, end with a tree identical to the one from `nums`. Count those rearrangements, leaving out `nums` itself.

Report the total after taking its remainder when divided by 10^9 + 7.

## Constraints

- `1 <= nums.length <= 1000`
- `nums` is a permutation of the integers from 1 to `nums.length`.
