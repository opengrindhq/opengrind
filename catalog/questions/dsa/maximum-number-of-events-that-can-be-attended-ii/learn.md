## Pattern

Choose a limited number of intervals that never overlap, for the largest total. Fill one row of best totals for each number of picks.

## Key insight

In order of last day, the events that end before an event starts are always the first few. So taking it means adding its value to one known total: the best from those first few, with one pick fewer.

## Questions that lead there

1. Show `question`. Which events could you attend together, and what does each choice block?
2. What if you always take the most valuable event that fits? Show `best-first`, then step through it.
3. For one event there are only two choices. What are they, and what does each one cost you?
4. If you take an event, which earlier events can still count, and how many picks are left for them?
5. Show `scan`, then step through it. What does each row stand for, and why does taking an event look at the row above?
6. How many checks is that for 100,000 events and 10 picks?
7. Where do the green boxes sit in every step? Show `front`, first as given, then by last day.
8. So what single number do you need for each event, and how would you find it quickly?
9. Show `two-boxes`, then step through it. Which two boxes does each step read, and why are the rest not needed?

## Traps

- **Taking the most valuable event first.** Ask: "What does that one event block?" Let them run `greedy-trap`.
- **Letting an event start on the day another ends.** Ask: "Are the last days included?" Let them run `shared-day-trap`.
- **Adding to the row being filled.** Ask: "How many picks has that total already used?" Let them run `three-same-width`.
- **Counting only events that are taken.** A box may be best without its newest event. Ask what happens to the total to the left, and let them run `all-overlap`.

## Prerequisites

- Sorting a list of triples by one of the numbers.
- Finding the first place in a sorted list where a value fits.
- Filling a grid where each box is worked out from earlier ones.
