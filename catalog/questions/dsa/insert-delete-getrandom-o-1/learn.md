## Pattern

A list for the random pick and a hash map for finding, kept in step on every change. A remove fills its gap with the last value.

## Key insight

A set has no order, so any value may fill the gap a remove leaves. The last value can do it in one move, because taking it off the end leaves no new gap. The map finds the removed value and records where the moved one went.

## Questions that lead there

1. Show `question`. When the test reaches `get_random`, which values are in the set, and which answers are right?
2. To pick a value with one random number, how would you want the values stored?
3. Keep them in one list, then. What must `insert` and `remove` do? Show `scan`, then step through it.
4. Which calls read the whole list? What did the brace mark, and why did those values have to move?
5. What could tell you a value's position without reading the list?
6. Does the order of the values matter to any of the three methods?
7. Show `fill-gap` and step to the first remove. Why does nothing move here?
8. The next call is `remove(8)`, in the middle. Which value could fill the gap with the least work? Step on and see.
9. What would go wrong on `remove(9)` if the map still had the old position of 9?
10. Show `every-call`, then step through it. Why is each value equally likely in `get_random`?

## Traps

- **Not recording the moved value's new position.** Ask what the map says about that value now. Let them run `moved-position`.
- **Filling a gap that isn't there.** When the removed value is the last one, its slot is gone. Let them run `remove-last-value`, then go back to the first remove in the picture of the gap.
- **Adding a value twice.** A second insert must return false and change nothing. Let them run `duplicate-insert`.
- **Searching the list on every call.** Right on small tests, too slow on large ones. Let them run `scan-killer`.

## Prerequisites

- Hash maps and their constant-time lookups on average.
- Lists that grow and shrink at the end in constant time on average.
- Choosing a random position in a list.
