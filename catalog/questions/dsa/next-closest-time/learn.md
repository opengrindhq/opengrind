## Pattern

Clock arithmetic on a small set of digits. Enumerate what the digits can make, then pick the one that comes next.

## Key insight

The clock has only 1440 minutes, and the digits limit what can be built. Either walk the clock forward or list every arrangement of the four digits. Both are quick. The hard part is the rules: the hour and the minute must be real, and the clock wraps past midnight.

## Questions that lead there

1. How many minutes are there in a day? What is the cost of checking each one?
2. If the minute rolls over into the next hour, which digits does the new hour need?
3. What happens after the last minute of the day?
4. How many ways are there to place four digits in four slots?
5. Which of those placements are real clock times?
6. If nothing else works, what should the answer be?

## Traps

- **Checking only the minutes.** Ask: "When the minute rolls over, what does the new hour need?" Let them run `hour-changes-trap`.
- **Stopping at midnight.** Ask what the clock shows after `23:59`. Let them run `wrap-past-midnight`.
- **Returning the same time too early.** When the only answer is the same time, a whole day has passed. Ask why. Let them run `all-one-digit`.

## Prerequisites

- Converting between hours and minutes, and back.
- Modular arithmetic for wrapping around a day.
