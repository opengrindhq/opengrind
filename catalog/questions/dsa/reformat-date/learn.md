## Pattern

Split a short text into parts, read each part by its own rule, and write them back in a new form.

## Key insight

The three parts always come in the same order, so each has its own rule. The suffix always has two letters, so count from the end of the day. The month's number is its place in a list of names, plus one. Then write every number at its full width.

## Questions that lead there

1. Show `question`. Which three parts does the date have, and what stands between them?
2. In which order must the answer have them?
3. Which part can be copied as it is?
4. How many digits can a day have? How many letters can its suffix have?
5. So from which end would you count to get only the digits?
6. How can a list of the twelve names turn a month into a number? Show `read`, then step through it.
7. Stop at the step that finds the month. Is its place already its number?
8. How many digits does the answer need for the month and for the day?
9. What is missing when the month is 2? Show `write`, and compare the month with the day.
10. What does the code return if it writes plain numbers? Show `no-zero`.
11. What if it takes the first two characters as the day? Show `first-two`, and look for the red letter.
12. Does the work grow with anything in the input?

## Traps

- **Plain numbers for the month and the day.** Ask: "How many digits does the answer have for a day of 7?" Let them run `single-digit-both`.
- **Taking the first two characters as the day.** Ask: "Where does the number end in 1st?" Let them run `first-day-december`. In C++ and JavaScript, reading a number stops at the first letter, so the test passes there. Ask what the code relies on there.
- **Forgetting to add one to the place.** Ask: "Which place does the list give for January?" Let them run `first-of-century`.

## Prerequisites

- Splitting a text at spaces and reading a number from it.
- Finding the place of an item in a list.
