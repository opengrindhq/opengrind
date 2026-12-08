## Pattern

Go along a row, deciding one item at a time, where each choice depends only on the item before it.

## Key insight

The best total for a house in one colour needs only the best totals for the other two colours on the house before. The rest of the history can be forgotten.

## Questions that lead there

1. If you paint the first house, what does that choice rule out for the second?
2. For the second house, which earlier totals could you use?
3. What if you chose the cheapest colour each time? What can a cheap choice cost later?
4. How many totals do you need to remember at each house?
5. What is the answer once the last house is done?

## Traps

- **Cheapest local choice.** Ask what the cheap colour costs the next house. Let them run `greedy-trap`.
- **Forgetting the neighbour rule.** Ask whether two neighbouring houses can share a colour. Let them run `same-cheap-trap`.
- **Large rows of one colour.** Let them run `large-red-cheap`, where the cheapest plan has to alternate.

## Prerequisites

- Loops over a list of rows.
- Taking the minimum of a few values.
