## Pattern

Two pointers moving the same way: one over the indices, one over the key positions.

## Key insight

As the index moves right, its reach moves right too. So a key position that is too far left for one index is too far left for every later one, and can be dropped for good.

## Questions that lead there

1. Show `question`. Position 1 holds no key. Why does it count, and why doesn't position 0?
2. How would you check one index with no cleverness at all? Show `every-neighbour`, then step through it.
3. How many positions can one index look at, for a given `k`? So how many looks for the whole list?
4. Most of the blue cells are looks at positions that could never help. Which positions are worth looking at?
5. Write those positions down in order. Show `sweep` at its start. What does each column stand for?
6. Step to the index where the first key is too far left. Can that key help any later index?
7. Look at the first key that is left. If it is too far right, could a later key be in reach?
8. So how many keys must each index look at? Step through the rest of `sweep`.
9. What happens after the last key has been dropped?

## Traps

- **Marking only the indices after a key.** Ask: "Can a key to the right of an index make it count?" Let them run `left-side-missed`.
- **Leaving out a key exactly at the limit.** Ask whether the rule says "less than k" or "at most k". Let them run `exact-distance-only`.
- **Listing an index twice.** This happens when each key adds its whole reach to the answer. Ask what two keys close together do. Let them run `overlapping-keys`.
- **Reading past the last key position.** Ask what is left to read once every key is too far left. Let them run `key-at-start`.
- **Using only the first key.** Let them run `two-far-keys`.

## Prerequisites

- Arrays and a single pass over them.
- Distance between two indices as `|i - j|`.
