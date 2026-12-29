## Pattern

Turn a sorted list into its gaps, then find the largest gap in every window of a fixed width with a monotonic deque. The smallest of those is the answer.

## Key insight

Taking a value out of the middle only joins two gaps into a bigger one. So the best values to keep are a run with no holes. A run is a window over the gaps, and a gap is beaten for good once a later one is at least as big.

## Questions that lead there

1. Show `question`. If you keep 2, 7, 10 and 11, what is the largest gap?
2. How many ways are there to choose which values go? Could you try them all for 1,000 values?
3. Keep 7, 10, 13 and 14. Show `fill-the-hole` up to the first line. What did taking out the 11 do to the gaps around it?
4. Put the 11 back and remove the 7. Show the second line. Can any gap have grown?
5. So which choices are worth trying, and how many are there? Show `every-run`, then step through it.
6. Look at two rows next to each other. How much of the second row did the first already read?
7. A run of four values has how many gaps? So what slides, and by how much?
8. A gap of 1 is waiting when a gap of 2 arrives. Is there a window still to come that holds the 1 but not the 2?
9. And when a gap of 1 arrives behind a 2, can you forget the 1?
10. If you always drop the beaten ones, what order are the rest in? Show `slide`, then step through it.
11. How many times can one gap go in and come out?

## Traps

- **Always dropping the largest values.** Ask: "What if the bad gap is at the start of the list?" Let them run `keep-prefix-trap`.
- **Dropping whichever end has the wider gap, one at a time.** Ask: "Could a wide gap be hiding behind a narrow one?" Let them run `example-1`.
- **Taking the smallest gaps from anywhere.** Ask: "Are those gaps next to each other?" Let them run `alternating-gaps`.
- **Making the window one gap too wide.** Ask: "How many gaps do two values have?" Let them run `two-kept-equal`.
- **Reading the front before checking that it is still in the window.** Ask: "Which run does that gap belong to?" Let them run `keep-two-small`.

## Prerequisites

- Moving a window over a list with two positions.
- A deque, a list that adds and removes at both ends.
