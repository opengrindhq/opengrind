## Pattern

Greedy with counts: take the numbers in order, make the one choice that is safe, and keep only the counts that later choices need.

## Key insight

A run that already has three numbers can stop anywhere. So when a number starts a run, book the next two numbers for it at once. No run is ever short, joining a run is always safe, and two counts for each value replace the list of runs.

## Questions that lead there

1. Show `question`. Take the first 5. Where could it go? And the second 5?
2. If you kept every run in a list, what two facts about each run would you need?
3. Show `shortest-first` and step until both runs end at 6. Which run should get the 7, and why?
4. Show `first-found`, then step through it. What went wrong for run B, and at which number?
5. Suppose a run stops at 4 and another one opens at 5. What happens if you glue them together?
6. For 10,000 equal numbers, how many runs does the scan look through?
7. Length only matters while a run has fewer than three numbers. How could you make sure no run is ever that short?
8. If every run has three numbers already, does it still matter which one takes the next number? What do you need to remember about the runs?
9. Show `two-counts`, then step through it. Before each step, ask: is this number booked, can it join, or must it start a run?
10. Show `no-place` and step to the end. Which number is missing? Could another split have saved this list?

## Traps

- **Giving the number to the first run that fits.** Ask: "Which of the two runs can afford to stop?" Let them run `shortest-chain-trap`.
- **Checking only the next number before starting a run.** Ask: "What is the third number of that run?" Let them run `two-then-gap`.
- **Starting a run before trying to join one.** Ask: "Who else needed the 6 you just booked?" Let them run `example-1`.
- **Using a set instead of counts.** Ask: "How many copies of 2 have to find a place?" Let them run `example-2`.

## Prerequisites

- Counting how often each value occurs, with a hash map.
- Saying why a greedy choice is safe, at least informally.
