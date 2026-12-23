## Pattern

A sliding window with a map of counts. It takes in one character on the right each time, and drops characters on the left only while it holds too many different ones.

## Key insight

Adding characters never fixes a piece that has too many different ones. So once a start fails it is finished, and the left edge only moves forward.

## Questions that lead there

1. Put up question. What makes a run of characters count, and what is asked for?
2. How would you check every piece? Put up pieces and step through it. What does each row of the grid hold?
3. Look at the red cells. Once a piece fails, what happens to every longer piece from the same start, and why?
4. When a new character makes too many different ones, which end of the run can fix it?
5. What must you know about the characters in the run to tell how many are different, without reading them all again?
6. Put up window and step to where c joins. Why isn't dropping one a enough? When does a stop counting?
7. Step to the end. Why is every piece in a column settled by one step?
8. Put up stale and step through it. What does an entry at zero do to the window?
9. How far can each edge travel across the string? What does that say about the total work?

## Traps

- **Zero counts left in the map.** Ask: "After the last copy of a letter leaves, is that letter still in the window?" Let them run `stale-counts`.
- **Starting over at the character that breaks the window.** Ask: "Could the best run begin inside the old window?" Let them run `restart-trap`.
- **Case and spaces.** Ask: "Are capital A and small a the same character here? Is a space a character?" Let them run `case-matters` and `spaces`.

## Prerequisites

- Strings indexed by position.
- Hash maps for counting.
