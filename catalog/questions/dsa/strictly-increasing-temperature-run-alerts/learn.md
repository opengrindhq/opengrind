## Pattern

The last five readings, checked again at every position, are replaced by one number. It is the run: how many readings in a row go up and end here, its first reading included.

## Key insight

The last five readings all go up exactly when the run is at least 5. Each new reading adds one new pair, so one comparison updates the run.

## Questions that lead there

1. Show `question`. Which positions fire? How did you decide for position 5?
2. How would you check every position with no cleverness at all? How many comparisons does one position take?
3. Take the five that end at position 5 and the five that end at position 6. Which comparisons do they share, and which one is new?
4. You stand on a reading and know how many readings in a row go up and end here. What does that tell you about an alert here?
5. What happens to that number when the next reading is higher? When it is equal? When it is lower?
6. Why does it start again at 1 and not at 0?
7. Show `one-pass`, then step through it. At position 6 the run is longer than five. Why does the position still fire?
8. At position 11 the run is too short. Where would the five readings ending there begin, and what is wrong with them?
9. What if the code counted rises instead of readings, and still waited for five? Show `rises-short`, then step through it.
10. How much work did the run save over checking every five? Would it save more if an alert needed a thousand readings?

## Traps

- **Counting rises and waiting for five.** Ask: "How many rises are there between the first reading and the fifth?" Let them run `exactly-five`.
- **Starting the run again at 0.** The reading that did not rise is the first of a new run. Let them run `plateau`.
- **Firing only when the run is exactly five.** A longer run fires at every further position. Let them run `rising-long`.
- **Letting an equal reading count as a rise.** Ask: "Is 4 higher than 4?" Let them run `all-equal`.
- **Never starting the run again.** Then one rise anywhere still counts after a drop. Let them run `zigzag`.

## Prerequisites

- Walking a list once and comparing each item with the one before it.
- Adding items to the end of a list.
