## Pattern

Frequency counting: read the items once and keep one count for each name, in a hash map. Here a name gets its count even when the item adds 0.

## Key insight

A request tells us two things: that its manager exists, and whether to add 1. So no request is skipped, and a manager with nothing pending keeps a count of 0.

## Questions that lead there

1. Show `question`. Which manager has nothing pending, and what is returned for them?
2. How would you get the number for one manager, with nothing stored? Now do that for every manager.
3. Show `reread`, then step through it. Where do the names come from, and why not from the pending requests only?
4. How many times was each request read? What if all 100,000 requests had different managers?
5. Each request already names its manager. So what could you keep while reading the list just once?
6. Show `only-pending`, then step through it. Why is ana missing from what it returns?
7. What should happen the first time a name appears, when its request is not pending?
8. Show `one-reading`, then step through it. What does the second step change, and why does it matter?
9. In the last step, the counts are in the order the names first appeared. What is left to do?

## Traps

- **Skipping requests that are not pending.** Ask: "Does a manager with no pending requests belong in the answer?" Let them run `zero-pending-manager`.
- **Returning names in the order they appear.** Ask: "Which name should come first here?" Let them run `unsorted-names`.
- **Ordering by count.** Ask: "Does the biggest count go first, or the first name?" Let them run `example-2`, where the larger count belongs to the later name.
- **Counting every request.** Ask: "Does an approved request add to the count?" Let them run `single-approved`.

## Prerequisites

- Reading two lists together, position by position.
- Hash maps: storing a number under a name and finding it again.
- Sorting a list of names.
