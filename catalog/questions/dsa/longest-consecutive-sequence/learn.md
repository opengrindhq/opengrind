## Pattern

A hash set for instant "is this number here?" checks, and a count that starts only where a run begins.

## Key insight

A value whose number just below is in the set is inside a run that starts lower. So count up only from values whose number below is missing. Each run is then counted once, from its start, and every value is reached by one count, which keeps the whole walk linear.

## Questions that lead there

1. Show `question`. The run's values can sit anywhere in the list. What would you like to ask about a number, quickly?
2. Which store answers "is this number in the list?" in one lookup? What does it do with the repeated 6?
3. With that store, how would you measure the run that starts at one value?
4. Show `every-value`, then step through it. Look at the rows for 3, 4, 5 and 6: what do their counts have in common?
5. How many lookups does that cost on one run of 100,000 values?
6. Show `sorted-scan`, then step through it. Why does sorting put each run side by side? What does the sort cost?
7. Back to the grid: which rows were pure repeats? What do their values have in common?
8. Before counting from a value, what one lookup tells you that a run starts there?
9. Show `run-starts`, then step through it. How many times is each value tinted by the end?
10. If the set hands out 4 before 3, does skipping 4 still lose nothing?

## Traps

- **Counting a repeat as a break.** Ask: "After sorting, is the second 6 one more than the first?" Let them run `repeat-trap`.
- **Starting only at the smallest value.** Ask: "Must the longest run hold the smallest number?" Let them run `start-not-smallest`.
- **Counting from every value.** Ask: "How many times is a long run counted?" Check `one-long-run`.

## Prerequisites

- Sets: adding a value, and asking whether a value is in it.
- Sorting a list, and the cost of a loop inside a loop.
