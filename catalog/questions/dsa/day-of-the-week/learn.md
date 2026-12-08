## Pattern

Measure the distance from a date you know, then reduce it to a position in a repeating cycle.

## Key insight

A week repeats every seven days. So only the number of days from a known date, taken modulo seven, decides the weekday. Leap years are the one thing that makes the count uneven.

## Questions that lead there

1. Pick a date you know the weekday of. How many days lie between it and the date you are given?
2. Which years in that stretch have an extra day?
3. Which years are leap years? Are there any that look like leap years but are not?
4. Once you have a total day count, what does the remainder after dividing by seven tell you?
5. Can you fold the months into one table, so there is no loop?

## Traps

- **Treating every fourth year as a leap year.** Ask whether 2100 has a February 29, and whether the rule holds for years divisible by one hundred. Let them run `century-trap`.
- **Forgetting that January and February belong to the year before.** Ask what your formula says for the first of January in a year that starts a new cycle. Let them run `january-trap`.

## Prerequisites

- Remainders and the modulo operator.
- The leap year rule.
- Loops over a range of years, at least in small cases.
