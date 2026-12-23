## Pattern

Comparing each row with the row for the day before it, when some days have no row at all. The running example is five greenhouse readings stored out of date order, with one missing date and two days in a row at the same temperature.

## Key insight

"The day before" is a date, not a place in the table. Work out the date one day earlier, then look for the reading that has it. When no reading has it, there is nothing to compare with, and a plain join drops the day. Then keep a day only when it is strictly warmer.

## Questions that lead there

1. Look at the readings as stored, then day by day (picture: day-by-day). Which date has no reading, and which days should be in the answer?
2. Compare each row with the one whose `reading_id` is one less (picture: row-above). Which day does it report wrongly, and which does it miss?
3. For each date, what is the date one day earlier, and which row has it (picture: find-day-before)? Which dates find no row, and what should happen to them?
4. Each pair now holds two temperatures (picture: strictly-warmer). Which pair is a tie, and what does `>=` do with it?
5. Now sort by date and take the previous reading instead (picture: previous-reading). When is the previous reading not the day before, and what test is missing?

## Traps

- **Comparing with the row above.** They match on the `reading_id` one less. Ask: "Which day does the row just above 4 April describe?" Let them run `out-of-order-insert`.
- **Ignoring the missing day.** They sort by date and trust the previous reading. Ask: "How many days lie between 3 March and the reading before it?" Let them run `missing-date-gap`.
- **Accepting equal temperatures.** They write `>=` for "warmer than". Ask: "Was 2 May warmer than 1 May?" Let them run `equal-temperature-pair`.

## Prerequisites

- Filtering rows with `WHERE` and a comparison.
- Joining two tables on a condition after `ON`.
- Giving a table a second name with `AS`, so it can be read twice.
- Dates stored as `YYYY-MM-DD` text sort in date order.
