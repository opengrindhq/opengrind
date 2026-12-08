## Pattern

Count the valid pieces ending at each position, by tracking how far back the last of each required item sits.

## Key insight

Once a start works for some right end, it still works for every longer right end. So at each right end you only need to know where the valid starts stop. That point is set by the letter that appeared longest ago, which is the earliest of the three most recent positions.

## Questions that lead there

1. Write the check-every-substring idea out loud. How many substrings is that for 50,000 characters?
2. For one right end, how many different starting points still work?
3. If a start works for an end, does it work for the next end too?
4. Which of the three letters decides how far back the starts go?
5. What happens to that count when a letter is missing altogether?
6. What single number do you need to remember for each letter?

## Traps

- **Counting one substring per right end.** Ask how many starts work at the c in `aabc`. Let them run `aabc`.
- **Using the latest of the three positions.** Ask which letter decides where the valid starts stop. Let them run `shortest-cab`.

## Prerequisites

- A single pass with a running total.
- Counting how many starts fall in a range.
