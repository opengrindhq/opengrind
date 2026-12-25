## Pattern

A sliding window with a map of counts. It adds one value on the right each time, and drops values on the left only while the value just added is over k.

## Key insight

Adding values never lowers a count. So once a start goes bad it stays bad, and the left end only moves forward.

## Questions that lead there

1. Put up question. What makes a subarray good, and what is asked for?
2. How would you check every subarray? Put up every and step through it. What does each row of the grid hold?
3. Step to where start 0 stops. Why is every longer subarray from there bad too?
4. Compare the rows of start 1 and start 2. What did we count twice?
5. When one value joins a good subarray, which counts can go over k?
6. Put up window and step to where the third 4 joins. Which values have to go, and which can stay?
7. Step to the end. Why does one step settle a whole column?
8. Put up drops and step to the first red count. Is one drop enough? How do you know when to stop?
9. How often can each value join the window, and how often can it be dropped? What does that say about the total work?

## Traps

- **Dropping only one value.** Ask: "Is the value you dropped a copy of the one that is over k?" Let them run `shrink-trap`, then put up one-drop.
- **Treating k as 1.** Ask: "How many copies of a value are allowed when k is 2?" Let them run `reset-trap`.

## Prerequisites

- Arrays and positions.
- Hash maps for counting.
