## Pattern

Sort by two keys, the group and then the time, so that neighbours in the list are the pairs to compare.

## Key insight

Once the updates are sorted by container and then by time, the update just before any other in time is its left neighbour. One pass then sees every rise and every fall.

## Questions that lead there

1. Show `question`. Pick one update. Which other update does it have to be compared with?
2. Where in the input could that other update be?
3. How would you find it with no cleverness at all? Show `look-back`, then step through it.
4. How many reads is that for 100,000 updates?
5. What is each of those searches looking for? Is there an order where it would always be in the same place?
6. What should come first in that order, the container or the time? What goes wrong the other way round?
7. Show `scan` at the start. Where is the update just before each one now?
8. Step through `scan`. What do you need to remember about the current container?
9. What happens to that when a new container starts?

## Traps

- **Comparing in input order.** Ask: "Was the update on the left really earlier?" Let them run `timestamp-order-trap`.
- **Forgetting to reset the two flags.** Ask what container 20 inherits from container 10. Let them run `many-containers`.
- **Counting an unchanged limit as a rise.** Ask what 8, then 8 again, should do. Let them run `flat-then-fall`.
- **Sorting by time alone.** Containers get mixed together again. Ask whose update is on the left. Let them run `large-ids-and-times`.
- **Counting any two changes.** Two rises are two changes but no fall. Let them run `rises-given-out-of-order`.

## Prerequisites

- Sorting with a custom order, by one key and then another.
- A single pass over a list that compares each item with the one before it.
- Sets, for the slower first approach.
