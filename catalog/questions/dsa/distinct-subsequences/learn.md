## Pattern

Dynamic programming over prefixes. Read one string letter by letter, and keep a count for each prefix of the other.

## Key insight

A new letter leaves every old way in place. It also ends new ways: one for each way to spell the prefix one letter shorter. So add the shorter prefix's count, as it was before this letter.

## Questions that lead there

1. Show `question`. Can you find two different ways to spell t here? What makes them different?
2. Take the first letter of s. What are the two things you can do with it?
3. Can one way belong to both choices? So how do you combine the two counts?
4. Show `every-choice`, then step through it. What do the numbers in a box mean?
5. Which boxes come up again? What would you need to keep, so the work isn't repeated?
6. Turn it round and read s from the start. If you know the count for each prefix of t, what does one new letter change?
7. Show `counts`, then step through it to the first e. Which prefixes can this e end?
8. Where does each arrow start, and why in the row above?
9. The code keeps only one row. Which prefix must change first? Show `wrong-order`, then step through it to the first e.

## Traps

- **Taking the first match.** Ask: "How many ways are there to spell cdc from ccdcdc?" Let them run `greedy-trap`.
- **Overwriting instead of adding.** Ask: "There are two a's in s and one a in t. How many ways are there?" Let them run `double-letter`.
- **Using one letter twice.** Ask: "Should the short prefixes or the long ones change first?" Let them run `three-in-a-row`.
- **Ignoring case.** Ask: "Does A match a?" Let them run `case-matters`.

## Prerequisites

- Subsequences, and how a subsequence differs from a substring.
- Recursion with two choices at each step.
- Filling a table one row at a time.
