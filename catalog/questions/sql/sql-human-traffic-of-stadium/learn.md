## Pattern

Stretches of consecutive numbers: give each stretch a label of its own, then keep the ones that are long enough. Here the numbers are days, and some days are missing.

## Key insight

Number the busy days in day order and subtract that count from the day number. Inside a stretch both go up by one, so the difference stays the same. It is the number of days left out so far, so every quiet, missing or uncounted day changes it. Busy days with the same difference are one stretch.

## Questions that lead there

1. Look at the log. Which day has no row at all, and which has a row but no count? (picture: log)
2. What ends a stretch of busy days? Find every kind of break here. (picture: log)
3. Which rows does "at least 100 visitors" keep? What happens to the day with exactly 100, and to the day with NULL? (picture: busy-days)
4. After the filter, days 2 and 4 sit next to each other. Count the busy rows in day order. From day 2 to day 4, how far does the count move, and how far does the day move? (picture: run-key)
5. Subtract the count from the day on every row. When does the result stay the same, and when does it change? What is it counting? (picture: run-key)
6. Suppose you used the row's place in the log instead of the day number. Which break would you miss? What if you counted every row instead of the busy ones? (picture: wrong-pairs)
7. Each stretch now has its own key. How do you find the stretches of at least three days? (picture: long-runs)
8. Grouping left one row for each stretch. How do you get its days back? (picture: answer)

## Traps

- **Counting every logged row.** A quiet day is a row too, so the day and the count both go up across it, and the stretches beside it join. Ask: "Across a quiet day, how far does your count move, and how far does the day number move?" Run `only-pairs`.
- **Using the row's place instead of the day number.** A missing day has no row, so the stretch looks unbroken. Ask: "What is day 5's place when day 4 has no row?" Run `gap-breaks-run`.
- **Testing for more than 100.** Ask: "Is a day with exactly 100 visitors busy?" Run `boundary-100`.
- **Looking only forward.** The candidate asks whether a day starts a block of three busy days, so the last two days of a stretch are lost. Ask: "In a stretch of seven busy days, which days start a block of three?" Run `whole-run`.

## Prerequisites

- Grouping rows with GROUP BY and filtering groups with HAVING.
- Joining two sets of rows on a shared column.
- Window functions, and how ORDER BY inside OVER numbers rows.
- How a comparison with NULL behaves.
