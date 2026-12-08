## Pattern

Putting rows in one fixed order when the first key ties, so a list reads like a table.

## Key insight

A sort checks its keys from most important to least. Each later key only matters when every earlier key is equal. Leave a key out, and tied rows come back in whatever order the engine happens to pick.

## Questions that lead there

1. In the example, Pell, Brevia and Tessa all have five golds. What decides which of them comes first?
2. Brevia and Tessa also have the same silvers. Which count separates them now?
3. Suppose Brevia and Tessa had the same bronzes as well. What would still give the list one fixed order?
4. Look at Orinda and Kallon. Both have three golds. Which count puts Orinda first?
5. If you sorted by golds alone, which pairs in the example would be out of place?
6. Write the keys in the order you would check them. Which key is checked last, and why must it exist?
7. Would the list change if the rows were inserted in a different order?

## Traps

- **Sorting on golds alone.** They sort by the first count and stop there. Ask: 'Brevia and Tessa both have five golds. What puts one of them ahead?' Let them run `equal-gold`.
- **Stopping before the bronzes.** They sort by golds and silvers and forget the third count. Ask: 'Zed and Abe have the same golds and silvers. What is left to separate them?' Let them run `equal-gold-and-silver`.
- **Leaving out the name.** They sort by all three counts and no name. Ask: 'Two nations have identical counts. Would the same query always give them in the same order?' Let them run `all-three-equal`.

## Prerequisites

- Sorting a table by one column, largest first or smallest first.
- Sorting by a second column when the first one ties.
- Comparing names as plain text.
- Reading a table where a row can have zero in every count.
