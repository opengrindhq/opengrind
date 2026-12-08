## Pattern

Group the items by a key, sort each group by time, and compare each item with the neighbours that fall in a moving window.

## Key insight

Only records with the same name can interact. Once they are grouped and sorted by time, the ones within an hour of a given record are one contiguous run. The run only moves forward, so a count of the cities inside it answers the question in a single step.

## Questions that lead there

1. Which records can be judged alone? Which need another record?
2. Can a record in one name's group ever be made suspicious by a record with a different name?
3. Once a name's records are sorted by time, which ones can be within an hour of a given record?
4. As you move along the sorted list, do the ones that fall out of range ever come back?
5. How do you tell, from a count of cities, whether any city differs from the record's own?

## Traps

- **Ignoring the city.** Ask: "Two records in the same city, five minutes apart, from the same name: suspicious?" Let them run `same-city-close`.
- **Missing the exact hour.** Ask whether a gap of exactly 60 minutes is within 60 minutes. Let them run `exact-hour-apart`.
- **Comparing only forward.** Ask whether a record listed later can flag the one listed before it. Let them run `out-of-order`.

## Prerequisites

- Splitting strings on a separator, and reading numbers from them.
- Grouping items with a map or dictionary.
- Sorting, and walking a sorted list with two indices.
