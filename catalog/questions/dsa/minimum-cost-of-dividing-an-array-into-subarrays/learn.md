## Pattern

Cut a list into numbered pieces at the least cost. Fill a table by number of pieces, and keep only the earlier cuts that can still win.

## Key insight

A later cut has less cost after it, so its total grows more slowly with the rate. Once it wins, it wins for good. Along one row the rate only rises, so a cut that falls behind can be dropped.

## Questions that lead there

1. Show `question`. If the whole list is one piece, what is its rate, and what is its price?
2. What does one more cut save, and what does it add?
3. The last piece ends at the end of the list. What do you need to know about the pieces before it?
4. Why is the cheapest total for the numbers before it not enough on its own?
5. Show `every-cut`, then step through it. Which boxes does a new box read? Why is the answer the least of the last column?
6. How many sums is that for 1000 numbers?
7. Stay in one row. Two cuts compete to start the last piece. Which one has less cost after it? Which one has usually paid more already?
8. So what happens to the two totals as the rate grows? Show `lines`, stage by stage. At which rates is the second cut the cheapest?
9. As the end moves right along a row, which way does the rate go? What does that say about a cut that has fallen behind?
10. Show `kept-cuts`, then step through it. At each red cut, ask why it can't win any more.
11. How often can one cut join and leave the list in a row?

## Traps

- **Charging every piece as the first.** The second piece adds two times k, not one. Let them run `tie-trap`.
- **Summing only the piece's own numbers.** The rate counts nums from the very start of the list. Let them run `example-1`.
- **Keeping one best total per column, whatever its number of pieces.** A cheaper total with more pieces makes later pieces dearer. Let them run `equal-numbers`.
- **Cutting after every number.** Each cut raises the rate of all that follows. Let them run `tie-trap`.
- **Dividing to compare two meeting points.** Whole-number division rounds them, so multiply both sides out instead. Ask what the two rates 7 ÷ 2 and 10 ÷ 3 round to.
- **Carrying the list of cuts into the next row.** What was paid before each cut has changed, so the old order means nothing. Ask which row those numbers came from.

## Prerequisites

- Running sums over a list.
- Filling a table from smaller answers.
- Reading a straight line: where it starts and how fast it climbs.
