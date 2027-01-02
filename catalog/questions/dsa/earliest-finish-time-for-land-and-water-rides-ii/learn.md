## Pattern

Greedy. Fix the order, take the first ride that ends soonest, then try every ride for the second place.

## Key insight

The second ride only cares when the first one ends. So a first ride that ends sooner is never worse, and only the soonest end of each kind matters.

## Questions that lead there

1. Show `question`. If land ride 0 goes first, when can the water ride begin?
2. What if the water ride opens later than that?
3. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 100,000 rides of each kind?
5. Say land goes first. What does the water ride need to know about the land ride?
6. Two land rides end at 5 and at 4. Can the one that ends at 5 ever be the better first ride?
7. So which land ride should go first? Show `soonest-land`, then step through it.
8. Now which water rides do we still have to try? Show `land-first`, then step through it.
9. Water ride 0 would end soonest on its own. Why is it not the best second ride here?
10. What is left to check? Show `water-first`, then step through it.

## Traps

- **Starting the second ride the moment the first one ends.** Ask: "Is that ride open yet?" Let them run `idle-wait-trap`.
- **Picking the first ride by when it opens.** Ask what happens when that ride is very long. Let them run `best-inside`.
- **Using the soonest-ending ride of each kind for both places.** After the first ride, an early opening no longer helps. Let them run `typical`.
- **Trying only land first.** Let them run `example-2`, where the short water ride fits in before the land ride opens.

## Prerequisites

- Arrays and a single pass that keeps a minimum.
- Saying why swapping one choice for another can't make a plan worse.
