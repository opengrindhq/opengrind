## Pattern

Pairing two lists that are each sorted on their own, slot by slot.

## Key insight

Sort each column separately and give every value its own position inside its column, repeats included. Then pair the two lists by position. The two columns never need to come from the same plot.

## Questions that lead there

1. In the example, which rain figure is the smallest, and which sun figure is the largest? Which plots hold them?
2. Put the rain figures in order from smallest to largest. How many figures are in your list, and how does that compare with the number of plots?
3. Two plots have the same rain figure. Where should each of those figures sit in the sorted list?
4. Look at slot 2. Which rain figure goes there, and which sun figure? Do they have to come from the same plot?
5. If you remove repeated figures first, does the list still have one entry for each plot?
6. If each list gets its own positions, what has to be true before you can line the two lists up?
7. Once the two lists line up by position, what does each row of the answer hold, and in what order should the rows come?

## Traps

- **Tied figures sharing a place.** They give equal figures the same position, so some slots repeat and others vanish. Ask: "In the dup-in-both table, how many plots have a rain figure of 4, and does each of them get its own slot?" Run `dup-in-both`.
- **Dropping repeats.** They take the distinct figures first and number those. Ask: "If all four plots have rain 5, how many entries should the rain list hold?" Run `identical-rain`.
- **Joining on the figure.** They match the two lists on the value instead of the position, so rows are lost or multiplied. Ask: "Rain holds 2, 5, 5, 9 and sun holds 9, 9, 4, 4. Which rows does a match on the figure itself produce, and how many should there be?" Run `same-pair`.
- **Keeping each plot's own pair.** They list each plot's rain and sun figures in plot order. Ask: "Is the first row of your answer the smallest rain figure in the whole table?" Run `twelve-plots`.

## Prerequisites

- Sorting a column with ORDER BY, both ascending and descending.
- Numbering rows inside a query with a window clause.
- Joining two subqueries on a shared column.
- Telling DISTINCT apart from keeping repeated values.
