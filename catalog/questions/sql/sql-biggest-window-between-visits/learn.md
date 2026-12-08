## Pattern

Gaps between neighbouring rows of the same group, where the last gap runs to a fixed date.

## Key insight

A gap needs a next row. The last visit has none, so it needs a stand-in: the fixed end date. Give every visit day its next day, use the end date when there is none, and then the longest gap is just the largest difference.

## Questions that lead there

1. In the example, take member 1 and list their visit days in order. How many days lie between the first two?
2. Between which two days is member 1's longest wait? Which visit comes just after the earlier of those two?
3. Member 1's last visit is on 20 June. What is the next visit for that row, and how many days lie up to 30 June?
4. Which visit days in the example have no next visit at all? What would your query do with them?
5. Suppose member 2 had come in twice on 2 June. How many visit days would there be, and would that change any wait?
6. Once each visit day has a number of days to its next visit, how would you get one row per member?
7. Imagine a member who visits in January and February only. Does the wait from February to 30 June appear anywhere in your query?

## Traps

- **Dropping the last visit.** They pair each visit with the next one and stop at the last. Ask: "What happens to the wait after a member's last visit?" Let them run `last-gap-longest`.
- **Losing a member whose visits share one day.** They compare only neighbouring rows, or join days to later days. A member who came in twice on one day only has one visit day, so no pair exists. Ask: "A member comes in twice on one day and never again. Which waits does that member have?" Let them run `same-day-visits`.
- **Losing members with one visit.** They pair visits with a join, so a member with one day disappears. Ask: "A member who comes in once, which waits does that member have?" Let them run `single-visit`.
- **Mishandling a visit on the end date.** They treat a visit on 30 June as having no wait at all. Ask: "How many days lie between a visit on 30 June and 30 June?" Let them run `end-date-visit`.

## Prerequisites

- Sorting rows within each member with ORDER BY.
- Subtracting dates stored as text, using julianday.
- The idea that a missing neighbour needs a stand-in value.
- Grouping rows and taking a maximum per group.
