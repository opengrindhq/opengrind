## Pattern

A running total over the last seven calendar days, quiet ones included.

## Key insight

Seven days means seven calendar days. A quiet day has no bills, but it still takes one of the seven places. Forget that, and any run across a gap reaches too far back.

## Questions that lead there

1. In the example, add up the takings for 7 March by hand. Which calendar days did you include?
2. Which of those seven days had no bills? Did they still take a place in the run?
3. Look at 8 March. Which bills have dropped out of its run, and why?
4. Suppose you took the last seven bill rows, not seven days. On 8 March, how far back would they reach?
5. What would the table need, before you add anything up, for seven rows to mean seven days?
6. Once every calendar day has its own row, how would you total the run for each day?
7. Which days should appear in the answer? Does 3 March, which has a bill, belong there?

## Traps

- **Counting bill rows.** A busy day is reported once per bill, or counted as several days. Ask: "How many rows does 8 May give in your result?" Let them run `same-day-bills`.
- **Skipping quiet days.** Only days with bills are in the run, so a gap disappears. Ask: "What happens to the run of 11 November if 8 and 9 November are missing?" Let them run `gap-inside-runs`.
- **Reporting quiet days.** The calendar is filled, then every complete run is reported. Ask: "Look at 8 November in your result. Was anything paid that day?" Let them run `gap-inside-runs`.
- **Starting the run too early.** A day five days after the first bill is reported. Ask: "How many days of data sit behind the sixth day of the table?" Let them run `exactly-seven-days`.
- **Keeping an old bill.** The run reaches back seven days, so it covers eight. Ask: "On 8 October, does the bill of 1 October still belong?" Let them run `bill-just-outside-run`.
- **Averaging the bills.** The bills in the run are averaged, not the total divided by 7. Ask: "On 16 June, what are you dividing by?" Let them run `silent-days`.

## Prerequisites

- Grouping and summing rows.
- Adding days to a date stored as text.
- A sum over a range of days.
