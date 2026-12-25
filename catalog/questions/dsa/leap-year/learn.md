## Pattern

A rule with exceptions, checked with remainders. The exception that beats the others is asked first.

## Key insight

A multiple of 4 is a leap year, except a century year, which must be a multiple of 400. A later rule beats an earlier one, so ask about 400 first.

## Questions that lead there

1. Show `question`. How many days does each answer stand for?
2. What is the simplest rule you know for leap years? What does it say about 2023 and 2024?
3. Show `layers`, then step to the first rule. A year is a little shorter than 365 and a quarter days. Which of these four answers is wrong, and why might the calendar need a correction?
4. Suppose every century year becomes No. Which year is right now, and which one just went wrong? Take the next step.
5. The years 1600, 2000 and 2400 are leap years, but 1800, 1900 and 2200 are not. What do only the first three share? Take the last step.
6. How can code tell that a year is a multiple of some number?
7. If a year is a multiple of 400, can any other rule change its answer? So which check would you ask first?
8. Show `checks`, then step through it. Why does 2023 never need the check for 100?
9. Can a year end in a fifth way?
10. How many remainders does each year need, and how does the total grow with the number of years?

## Traps

- **Calling every multiple of 4 a leap year.** Ask how many days 1900 had. Let them run `century-trap`.
- **Forgetting the rule for 400.** Ask what their code says about 2000. Let them run `leap-400-trap`.
- **Putting the check for 100 around everything.** Ask which checks 2000 has to pass with those brackets. Let them run `leap-400-trap`.

## Prerequisites

- Remainders, and what a remainder of 0 means.
- Joining conditions with "and", "or" and brackets.
