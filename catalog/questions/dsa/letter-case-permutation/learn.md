## Pattern

Every combination of small, separate choices, built one position at a time.

## Key insight

A letter has two choices and a digit has one. Build the answers one character at a time: each letter doubles the list, and each digit is added to every answer without changing the count. Each way to choose the cases appears exactly once.

## Questions that lead there

1. Show `question`. Which characters have a choice to make, and which don't?
2. Before listing anything, how many answers should a string with three letters have? What do its digits add to that count?
3. Suppose you have every answer for the characters so far. What happens to them when the next character is a letter? Show `grow`, then take its first step.
4. The next character is a digit. How many lines should leave each box now? Take the next step.
5. What should the last column hold? Take the last step.
6. Point at one answer in the last column. How many paths lead to it, and what does that say about misses and repeats?
7. Now a version stops when it meets a digit. What will it return? Show `digit-stops`, then step through it.
8. Each pass writes the whole list again. What does that cost when most characters are digits, and when all are letters?

## Traps

- **Stopping at a digit.** Ask: "It has no choice to make, but does it belong in the answer?" Let them run `digits-only`.
- **Giving a digit two choices.** Ask what its upper case is. Let them run `single-digit` and count the answers.
- **Changing the whole string at once.** Ask whether the first letter can be upper case while the last is lower case. Let them run `mixed-trio`.

## Prerequisites

- Lists, joining strings and a loop inside a loop.
- Counting combinations: each separate choice multiplies the total.
