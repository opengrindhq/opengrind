## Pattern

Adding up a fixed table. The answer is a sum over the parts that come before the target, plus a small correction for the target itself.

## Key insight

The day number is the total length of every earlier month, plus the day of the month. Only February changes length from year to year, and a year is a leap year by a rule with one exception: century years count only when they divide by 400.

## Questions that lead there

1. Which parts of the date change the answer? Does the year matter, or only the month and day?
2. If the date is in March, which months come before it, and how many days do they hold?
3. Does February always have the same number of days?
4. What makes a year a leap year? Is there any year that breaks the simple rule?
5. Once you know February's length, what is left to add?

## Traps

- **Every fourth year.** Ask: "Was 1900 a leap year?" Let them run `century-not-leap`.
- **February fixed at 28.** Ask: "How many days does February have in 2000?" Let them run `leap-century`.

## Prerequisites

- Reading parts of a string as numbers.
- Lists of values and summing a prefix of them.
- The Gregorian leap-year rule.
