## Pattern

Fill a fixed pattern one position at a time, taking the largest value that keeps the whole thing valid.

## Key insight

The hour decides what the minutes can be, so settle the hour first. Each question mark then takes the largest digit that the rules still allow.

## Questions that lead there

1. Which digits of the time can make it later, and which can make it invalid?
2. If the first hour digit is a question mark, what does the second hour digit allow?
3. Can the first hour digit ever be 1 when the second is 3?
4. Once the hour is set, what is the largest digit for the first minute spot?
5. What is the largest digit for the last minute spot?

## Traps

- **Minutes capped too low.** Ask: "What is the largest last digit a minute can have?" Let them run `zero-hour-open-minutes`.
- **Always putting 1 in the first hour digit.** Ask whether 13 is a valid hour on a 12-hour clock. Let them run `one-first-digit-trap`.
- **Rejecting a first digit of 1 too eagerly.** Ask whether 11 is a valid hour. Let them run `one-second-digit`.
- **Ignoring the second hour digit.** Ask how the second hour digit changes the first. Let them run `nine-second-digit`.

## Prerequisites

- Reading a fixed-width string by position.
- Valid ranges of hours and minutes on a clock.
