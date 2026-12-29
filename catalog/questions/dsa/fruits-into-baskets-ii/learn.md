## Pattern

Simulation: follow the rule one fruit type at a time, with a scan from the left that stops at the first basket that works.

## Key insight

A basket fails for one of two reasons: it is taken, or it is too small. The first one from the left that fails neither test is the leftmost, so the scan can stop there.

## Questions that lead there

1. Show `question`. The first fruit type needs 4. Which basket does the rule give it, and why not the first one?
2. The next fruit type needs 2. Which basket does it get? What has to be true of a basket before it can be used?
3. What must we remember from one fruit type to the next?
4. How would you find the right basket with no shortcuts at all? Show `every-option`, then step through it.
5. How many checks did that make for 4 fruit types and 4 baskets? How many for 100 of each?
6. Look at the list under the grid. Which entries were ever used?
7. So when can the search for one fruit type stop? Show `scan`, then step through it.
8. At each cross, ask for the reason: taken, or too small?
9. When do we know a fruit type is unplaced?
10. When does stopping early save nothing?

## Traps

- **Giving up at the first free basket.** Ask: "This one is too small. Could a later one still hold it?" Let them run `small-first-basket-trap`.
- **Forgetting to mark a basket as taken.** Ask who is already in that basket. Let them run `wide-gaps`.
- **Choosing the basket with the least room to spare.** Ask them to read the rule again. Let them run `leftmost-not-tightest`.
- **Needing more room than the quantity.** Ask whether a basket of 5 can hold 5. Let them run `single-fit`.
- **Counting a fruit type as unplaced at every failed check.** Ask when we can be sure that no basket works. Let them run `ascending-baskets`.

## Prerequisites

- Arrays, and one loop inside another.
- Leaving a loop early, and knowing afterwards whether it stopped early.
