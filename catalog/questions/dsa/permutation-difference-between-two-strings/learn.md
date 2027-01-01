## Pattern

Hash map lookup: read one string once and store where each letter is, then answer every question from the table.

## Key insight

No letter repeats, so each letter has exactly one position in `t`. Write all of them down in one pass, and no search is ever needed.

## Questions that lead there

1. Show `question`. Pick the letter l. Where is it in `s`, where is it in `t`, and how far apart are those?
2. With no cleverness at all, how would you find each letter's position in `t`? Show `search`, then step through it.
3. Look at the first column. How many times was p read again, and did its position ever change?
4. How many positions in `t` can one letter have? Could that answer change while we work?
5. So what could we write down before walking `s`? Show `write-down`, then step through it.
6. Now take the letters of `s` one at a time. What do you look up, and what do you add? Show `add-gaps`, then step through it.
7. The letter l goes from 1 to 4, and 1 − 4 is below zero. What should it add to the total?
8. How many times is each string read now?

## Traps

- **Leaving out the absolute value.** Moves right and moves left cancel, so the total is always 0. Let them run `swap-two`, which should give 2.
- **Counting the letters that moved.** Ask how much one letter adds when it moves two places. Let them run `moved-count-trap`, which should give 4 and not 3.
- **Storing positions from s instead of t.** Every letter is then compared with itself, so every gap is 0. Let them run `example-1`, which should give 2.

## Prerequisites

- Walking a string with its positions.
- Storing a value under a key and looking it up.
- Absolute value as a distance.
