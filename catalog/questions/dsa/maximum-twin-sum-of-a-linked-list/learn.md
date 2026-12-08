## Pattern

Pairs that mirror each other around the middle of a list, found without an index.

## Key insight

A linked list cannot be read from both ends. Find the middle with one pointer that moves twice as fast as another. Then reverse the second half, so that walking both halves together pairs each node with its twin.

## Questions that lead there

1. Work out the twin of node 0 and of node 1 in a list of six nodes. What is the pattern?
2. If the list were an array, how would you pair the values? What does a linked list stop you doing?
3. How can you find where the second half starts without counting first?
4. Once the second half is reversed, which node does the head meet at each step?
5. Why must you save the next node before you change a link?

## Traps

- **Taking the outside pair.** Ask: "Is the widest pair always the best?" Let them run `middle-pairs-win`.
- **Adding the two biggest values.** Ask: "Are the two biggest values twins?" Let them run `largest-values-trap`.
- **Missing the middle pair.** Ask: "Where does the second half start in a list of two nodes?" Let them run `two-nodes`.

## Prerequisites

- Walking a linked list and following `next` links.
- Reversing a linked list in place.
- Two pointers moving at different speeds.
