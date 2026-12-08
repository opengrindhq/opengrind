## Pattern

Finding a middle value when each value comes with a count, so the list is never written out.

## Key insight

Each fare group covers a block of positions in the sorted list of riders, and its block starts right after the riders of all cheaper groups. Add up the riders in fare order. The first group whose total reaches a middle position holds that median. No rider needs a row of its own.

## Questions that lead there

1. In the example, how many riders are there, and which position in the list is the middle one?
2. If each rider were written on their own line, sorted from the lowest fare, which fare would sit on that middle line?
3. Does a row count once, or once for each rider it stands for? What does that change about where the middle falls?
4. In a table where one fare has five riders and two other fares have one rider each, how many positions does the first fare cover?
5. If the total is even, which two positions give the median, and could those two positions fall in different fare groups?
6. In what order must the fare groups be added up so that each group covers the right positions?
7. Once you know the position of the middle rider, how can you find the first fare group whose riders reach that position?

## Traps

- **Taking the middle row.** They pick the middle row of the table and ignore how many riders each row holds. Ask: 'In a table where one fare has five riders and two others have one each, what fare does the middle rider pay?' Run `frequency-skew`.
- **Dropping the second middle.** With an even total they return only the lower middle fare. Ask: 'Four riders pay 10, 10, 30 and 30. What should the median be?' Run `even-adjacent`.
- **Summing in tally order.** They add the riders up in the order the rows were inserted. Ask: 'Which row holds the lowest fare, and does the insert order match the fare order?' Run `unsorted-rows`.
- **Counting zero-rider rows.** They let rows with no riders take up positions, or act as a total. Ask: 'If every row has 0 riders, how many entries does the list have, and what should come back?' Run `no-riders`.

## Prerequisites

- Sorting rows with ORDER BY.
- Summing a column over rows taken in a set order.
- Integer division, and ROUND to one decimal place.
- Filtering rows with WHERE, including rows that hold zero.
