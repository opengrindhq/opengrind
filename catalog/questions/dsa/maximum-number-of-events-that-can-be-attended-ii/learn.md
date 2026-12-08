## Pattern

Pick a limited number of items on a line, where chosen items cannot overlap. Build the answer one count at a time.

## Key insight

Sorted by end day, an event can only follow the events that finish before it starts, and those always form the start of the list. So each event adds its value to the best total for that start of the list, using one fewer pick.

## Questions that lead there

1. If `k` were 1, what would the answer be?
2. Two events share a day. Can both be attended? What about two events where one ends the day the other starts?
3. If you already know the best total for the events that finish before this one starts, how does adding this event change the total?
4. Why does sorting by end day make the earlier compatible events always the first few?
5. How many rows does a table with one row per count need, and how many entries are in each row?

## Traps

- **Taking the most valuable event first.** Ask: "What does that one event block?" Let them run `greedy-trap`.
- **Letting an event start on the day another ends.** Ask: "Are the end days included?" Let them run `shared-day-trap`.

## Prerequisites

- Sorting a list of pairs by one of the numbers.
- Finding the first position in a sorted list where a value fits.
