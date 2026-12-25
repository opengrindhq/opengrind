## Pattern

Compare a row with its sorted version, place by place. When the values have a small range, a tally gives the sorted version without a sort.

## Key insight

Each place has one correct height, the one the sorted row holds there. The shortest height fills the first places, as many as it was counted, then the next height follows. So a tally of the heights is enough to know the correct row.

## Questions that lead there

1. Show `question`. Which height belongs at place 0, and how do you know?
2. Can you tell whether the 20 at place 1 is right by looking only at its neighbours?
3. What row would tell you what every place should hold? Show `compare`, then step through it.
4. Place 2 holds 10. Three players have that height. Does it matter which of them stands there?
5. Someone counts how often the row goes down instead. What would they get for 2, 3, 1? Show `drops`, then step through it.
6. Heights only go from 1 to 100. What could you keep for each possible height? Show `tally`, then step through it.
7. The counter for 10 says three. Which places does 10 fill in the correct row?
8. And which place does 20 fill, once 10 is used up?
9. So can you check every place without ever storing the correct row? Show `walk`, then step through it.
10. When would you go back to sorting a copy?

## Traps

- **Counting the drops.** Ask: "Does a drop between two neighbours tell you which places are wrong?" Let them run `descents-trap`.
- **Giving a repeated height one place.** Ask: "If a height was counted three times, how many places does it fill?" Let them run `duplicates-mixed`.
- **Sorting the row itself.** Ask: "After sorting in place, what is left to compare with?" Let them run `example-1`.
- **Sorting the wrong way.** Ask: "Which end of the correct row is the shortest player at?" Let them run `descending`.
- **Stopping the walk at 99.** Ask: "Which is the largest height a player can have?" Let them run `min-and-max`.

## Prerequisites

- Sorting a list, and comparing two lists place by place.
- Counting values with an array indexed by the value.
