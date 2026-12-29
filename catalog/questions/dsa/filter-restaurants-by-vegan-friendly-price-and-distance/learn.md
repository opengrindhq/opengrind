## Pattern

Filter in one pass, then sort by two keys: the rating, then the id.

## Key insight

Each restaurant passes or fails on its own row, so filtering is one pass. After that, one rule decides the order of any two restaurants: the higher rating first, and the higher id when ratings are equal. One sort with that rule does the rest.

## Questions that lead there

1. Show `question`. What do you need to know about the other restaurants to decide whether one of them passes?
2. Which values of price and distance still pass, right at the limit? Show `filters`, then step through it.
3. The limits here ask for vegan-friendly places only. What would change if `vegan_friendly` were 0?
4. Now only the kept ones matter. Which id must come first in the answer?
5. And after that one is taken, how do you find the next? Show `pick-the-next`, then step through it.
6. How many looks is that if 10,000 restaurants are kept? Which looks are repeated?
7. Take any two kept restaurants. What rule says which goes first? Can that rule ever fail to decide?
8. What can put a whole list in order from a rule about two items? Show `sort-once`, then step through it.
9. In the last step, two ratings are equal. What would a sort on rating alone have done with them?

## Traps

- **Reading 0 as "not vegan-friendly".** Ask: "If I don't mind either way, should a vegan-friendly place be thrown out?" Let them run `no-vegan-filter`.
- **Leaving ties to chance.** Sorting on rating alone keeps the order given. Let them run `tie-trap`.
- **Breaking ties with the lower id.** Ask them to read the tie rule again. Let them run `same-rating-all`.
- **Dropping a price on the limit.** Ask what "highest price allowed" says about that very price. Let them run `price-just-within`.
- **Dropping a distance on the limit.** The furthest distance allowed still passes. Let them run `distance-edge`.

## Prerequisites

- Reading a list of rows, and picking a value by its place in the row.
- Sorting with a key or a compare function.
