## Pattern

A total over the last seven calendar days, where some days have no rows at all.

## Key insight

Seven days are not seven rows. A quiet day, one with no bills, has no row but still takes one of the seven places. Give every calendar day exactly one row, with 0 for a quiet day. Then seven rows are seven days, and a window can add them up.

## Questions that lead there

1. Take 9 December. Which seven days end on it, and which of them have no bills? (picture: one-run)
2. That day has two bills. What must we do to the bills before one row can mean one day? (picture: daily)
3. Add up the last seven rows of those daily totals. How many calendar days do they cover for 9 December? (picture: seven-rows)
4. No bill names 4 December. How could we make a row for it from the day before? When should the list stop? (picture: make-days)
5. Which join keeps a day that has no total, and what should stand in place of the missing total? (picture: attach)
6. Now one row is one day. Which rows do you add for 9 December, and what changes one row down? (picture: window)
7. 6 December had a bill. Why is it not reported? And why does 8 December go, though its window is full? (picture: keep)
8. The seven days up to 9 December hold five days with bills. What do we divide by? (picture: average)
9. Could you add up a day's seven days without making any rows for quiet days? (picture: ranges)
10. With a date range, how far back must it start? And what does a day with two bills do if you start from the bills? (picture: slips)

## Traps

- **Seven rows of busy days.** The daily totals go straight into a window, so the rows reach past the quiet days. Ask: "How many calendar days do your seven rows cover for 10 November?" Let them run `gap-inside-runs`.
- **Reporting quiet days.** The days are filled in, and then every full window is reported. Ask: "Look at 8 November in your result. Was anything paid that day?" Let them run `gap-inside-runs`.
- **One row for each bill.** The query starts from the bills, so a day with two bills is reported twice. Ask: "How many rows does 8 May give in your result?" Let them run `same-day-bills`.
- **Starting too early.** A day five days after the first bill is reported. Ask: "How many days of data are there up to the sixth day of the table?" Let them run `exactly-seven-days`.
- **Eight days in the run.** The range starts seven days back, and both ends count. Ask: "On 8 October, does the bill of 1 October still belong?" Let them run `bill-just-outside-run`.
- **Averaging the busy days.** The daily totals are averaged, so the quiet days are left out of the division. Ask: "On 16 June, what are you dividing by?" Let them run `silent-days`.

## Prerequisites

- Grouping rows and adding them up.
- A left join, and what NULL means after it.
- Adding days to a date stored as text.
- What a window function is, at least in outline.
