## Pattern

Each value belongs to exactly one run. Find each run once, from its first value, and measure it.

## Key insight

A value whose predecessor is in the list is inside a run that starts earlier. So only the first value of each run needs to be counted, and the count walks forward through the set. Each number is then visited a constant number of times, which keeps the whole scan linear.

## Questions that lead there

1. If you could ask whether any number is in the list instantly, how would you measure one run?
2. Which numbers can be the start of a run?
3. What happens if you count from every number? How often is a long run counted?
4. How does a repeated value affect the run?
5. Does the longest run have to contain the smallest number?

## Traps

- **Counting a repeat as a break.** Ask whether the second copy of a value breaks the run. Let them run `repeat-trap`.
- **Starting only at the smallest value.** Ask whether the longest run must contain the smallest number. Let them run `start-not-smallest`.
- **Counting from every value.** Ask how many times a long run is counted, and whether that can be avoided. Check `one-long-run`.

## Prerequisites

- Sets and how quick a membership check is.
- Sorting and scanning a sorted list, and why it helps.
