## Pattern

Split the list into two groups with one pass of swaps, then sort each group in its own direction.

## Key insight

Whether a value is odd decides its group, and one look at the value tells you. Once the odd values are all in front, no value changes group again. So what is left is two ordinary sorts, one on each side of `odd_end`.

## Questions that lead there

1. Show `question`. Which value must come first, and why that one?
2. Take any two values. How do you decide which goes first?
3. With only that rule, how would you fill the list from the front? Show `pick-places`, then step through it.
4. How many values does each step scan? What does that come to for 100,000 values?
5. What can you tell about a value without comparing it to any other?
6. How could one pass bring all the odd values to the front, without a second list? Which place does the next odd value go to?
7. Show `gather`, then step through it. Before each swap, ask which value will move back, and whether that is allowed.
8. What is right about the list now, and what is still wrong?
9. What does each half need? Show `sort-halves`, then step through it.
10. Could we sort first and gather after? Show `sorted-too-early`, and ask what happens to the blue values.
11. Which part costs the most?

## Traps

- **Sorting both halves from smallest to largest.** Ask: "Which way do the odd values run?" Let them run `odd-trap`.
- **Sorting before gathering.** The swaps break the order of the even values. Let them run `example-1`.
- **Building a new list and leaving the old one alone.** In Python, assigning a new list to the name nums changes nothing for the caller. Ask who sees the result. Let them run `example-1`.
- **Sorting numbers as text in JavaScript.** Its sort compares text unless you give it a rule, so 10 comes before 4. Let them run `evens-descending`.

## Prerequisites

- Telling odd from even with the remainder after dividing by 2.
- Swapping two values in a list.
- Sorting part of a list, in either direction.
