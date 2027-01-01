## Pattern

Prefix and suffix counts: one walk from each end stores, for every day, how long a stretch reaches it. Then each day is answered by reading two numbers.

## Key insight

If the guards don't rise from one day to the next, the stretch that never rises and ends at the first day goes on to the second. So each count is its neighbour's count plus one, or zero.

## Questions that lead there

1. Show `question`. With `time` 2, which days have enough days on both sides at all?
2. Take day 3. What must hold before it, and what must hold after it?
3. How would you check every day with no cleverness? Show `every-day`, then step through it.
4. Look down one column of the grid. What does it mean when more than one box in it is tinted?
5. Suppose you know that 2 steps in a row, ending at day 2, never rise. Day 3 has fewer guards than day 2. How many steps is it for day 3?
6. And if day 4 has more guards than day 3? Show `falling-pass`, then step through it.
7. For the days after, which neighbour's count do you need first? So which way do you walk? Show `rising-pass`, then step through it.
8. With both counts known, how do you tell a good day? Show `both-counts`, then step through it.
9. Day 0 has no days before it. Which count rules it out?

## Traps

- **Checking only the days before.** Ask what the days after must look like. Let them run `falling-steps`, where the guards keep falling.
- **Breaking on equal days.** With `>` and `<`, level stretches count as nothing. Let them run `all-equal-run`.
- **Asking for more than time steps.** A count equal to time is enough. Let them run `example-1`, where day 3 has exactly 2 steps after it.
- **Checking each day from scratch.** It is right but slow. Ask how many comparisons `plateau` needs, with 100,000 equal days and a time of 30,000.

## Prerequisites

- Arrays, and walking one from either end.
- Keeping a count that grows by one or goes back to zero.
