## Pattern

Lining up several lists side by side, one row per position, so that short lists leave empty cells.

## Key insight

Each column is its own list. A name's position is its place inside its own district, not its place in the whole table. Number the names inside each district first. Then line the rows up by position, and leave a cell empty when a list has run out.

## Questions that lead there

1. Write the three columns for the example on paper. How many rows does the answer need, and what sets that number?
2. In harbour, which name is in row 2? What decides that?
3. Hillside has only two names. What goes in row 3 of its column?
4. If you number all pupils together in one list, do the harbour names come out at positions 1, 2 and 3? What does that tell you?
5. Once each pupil has a number inside their district, how would you put the position 2 name of every district on the same row?
6. Riverside has one name. Where does the NULL in its second cell come from?
7. If a district had no pupils at all, how would you still make sure its column appears?

## Traps

- **Numbering by id.** The names come out in the order they were added. Ask: which name is first in harbour, Mira or Cal? Run `ids-not-alphabetical`.
- **Taking the row count from one list.** The rows stop when that list stops. Ask: which list decides how many rows the answer has? Run `harbour-shortest`.
- **Losing an empty district.** The column vanishes when nobody is in it. Ask: what happens to riverside's column when no pupil lives there? Run `riverside-empty`.
- **Uneven lists.** Cells go wrong once one list is much longer than the others. Ask: which row holds the last name of the longest list? Run `big-mixed`.

## Prerequisites

- Numbering rows inside groups.
- Joining a list of numbers to rows by value.
- Grouping rows and taking one value per group.
- Knowing that a missing match leaves an empty cell.
