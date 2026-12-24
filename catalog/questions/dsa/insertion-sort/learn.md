## Pattern

Insertion sort: keep the front of the array in order, and insert the next value into it, one value at a time.

## Key insight

The front is always in order. So a new value only has to pass the bigger values at the end of the front, and it can stop at the first one that is not bigger. Copying each bigger value one slot right makes the room.

## Questions that lead there

1. Show `question`. Where does the 1 have to end up, and how far is that?
2. What if each value may swap once with its left neighbor, in one pass? Show `one-swap`, then step through it. What stopped the 1?
3. Suppose the first three values are already in order. What has to happen to the fourth to make four in order?
4. Which front is in order before we do any work?
5. Show `front-grows`, then step through it. How much longer is the blue front after each pass?
6. In the pass that inserts 9, nothing moves. How could the code know that after one comparison?
7. The front has no empty slot. Where can we put the new value while we make room?
8. Show `make-room`, then step through it. Which slot is free after each copy?
9. When does the walk to the left stop? There are two cases.
10. How many copies does an array in reverse order need? And one already in order?

## Traps

- **Stopping before the first slot.** The walk must be able to compare position 0. Ask what happens when the new value is the smallest so far. Let them run `two-desc`.
- **One swap per value.** Ask how far one swap can carry a value. Let them run `three-reversed`.
- **Not saving the key.** The first copy writes over the new value's slot. Ask where that value is now. Let them run `smallest-last`.
- **Passing equal values.** Comparing with "bigger or equal" still gives the right numbers, so no test catches it. Ask what happens to two equal values, and how much work an array of equal values takes.

## Prerequisites

- Arrays and positions.
- A loop inside a loop, with the inner one walking left.
- Copying a value leaves the old one where it was.
