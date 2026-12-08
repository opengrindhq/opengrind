## Pattern

Parsing a short string with fixed parts, then printing it in a new fixed format.

## Key insight

The input always has three parts in the same order. Read each part by its own rule, then print them in the order the output needs. Nothing needs to be searched or compared.

## Questions that lead there

1. Write the three parts of the input. What is stuck to the day?
2. What does the output need that the input may not have?
3. What happens to a day of 7 when you print it as a plain number?
4. How do you turn a month name into a number?
5. Does the list of names start at 0 or at 1? What does that change?

## Traps

- **Plain numbers for the day and the month.** Ask what the output form says about one-digit values. Let them run `single-digit-both`.
- **Reading the first two characters of the day.** Ask what a one-digit day looks like before its suffix. Let them run `first-day-december`.
- **Forgetting the zero-based list.** Ask which number the list gives for January. Let them check against `leap-day`.

## Prerequisites

- Splitting a string and reading numbers from it.
- Formatting numbers with leading zeros.
