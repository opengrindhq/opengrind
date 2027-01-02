## Pattern

A sliding window over the positions of the zeros, where the window may span at most `k` characters.

## Key insight

A block of ones ends only at a zero left alone or at an edge. The zeros flipped inside it must fit in one stretch of `k`, so the block runs between the nearest zeros outside that group.

## Questions that lead there

1. Show `question`. One edit covers `k` neighbouring boxes. What happens to the ones inside it?
2. How would you find the best place with no cleverness at all? Show `every-placement`, then step through it.
3. How many boxes does that scan for 100,000 characters and `k` at 50,000?
4. Show `one-block` with the two green zeros. How far does the block of ones reach on each side, and what stops it?
5. So which positions do you need to work out its length?
6. When can two zeros be flipped by the same edit? Try zeros 1 and 4, then zeros 1 and 5, with `k = 4`.
7. Walk the zeros in order. When the newest zero is too far from the first one in your group, what do you do?
8. Could that dropped zero be useful again later? Show `zero-walk`, then step through it.
9. What stands in for the zero outside the group when there isn't one?
10. What if the string has no zeros?

## Traps

- **Reading `k` as a count of zeros.** Ask how far apart the two zeros are. Let them run `spread-zeros-trap`.
- **Measuring a group as last minus first.** It misses one box, so a group one box too wide slips in. Let them run `example-4`: it returns 8, not 6.
- **No zeros at all.** The walk never starts, and the best stays 0. Let them run `all-ones`.
- **Using 0 for the left edge.** The edge sits just before position 0, so it is `-1`. Let them run `zero-at-start`.

## Prerequisites

- Scanning a string once while keeping the best value so far.
- Counting the boxes between two positions, with and without the ends.
