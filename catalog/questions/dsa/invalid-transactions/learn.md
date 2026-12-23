## Pattern

Group the items by a key, sort each group, then slide a window along it while keeping counts of what is inside.

## Key insight

Only records with the same name can match. In one name's records sorted by time, those within 60 minutes of a record are one run. The run only moves forward. Its size, minus the count for the record's own city, says how many are in another city.

## Questions that lead there

1. Show `question`. Which record can you judge without looking at any other?
2. For the other rule, what must be true of the second record?
3. How would you find it with no cleverness at all? Show `every-pair`, then step through it.
4. Look at the crosses. Which comparisons could never have matched, whatever the times?
5. What could you do first, so those are never made? Show `by-name`, then step through it.
6. Inside one name's list, how would you put the records so that the close ones sit together?
7. When you move to the next record in time order, can one that fell out of the window come back?
8. You know how many records are in the window. What else must you count to tell whether one is in another city?
9. Show `slide`, then step through it. At 210, why is the record not suspicious when another is so close?

## Traps

- **Forgetting the city.** Ask: "Same name, ten minutes apart, same city. Suspicious?" Let them run `same-city-close`.
- **Missing the exact hour.** Ask whether 60 minutes is within the limit. Let them run `exact-hour-apart`.
- **Checking only later records.** Ask which of the two records in a match gets returned. Let them run `out-of-order`.
- **Checking only the next record in time order.** Ask what happens when the neighbour is in the same city. Let them run `neighbour-skip`.

## Prerequisites

- Splitting a string on commas and reading numbers from the parts.
- Grouping items in a hash map.
- Sorting, and moving two positions along a sorted list.
