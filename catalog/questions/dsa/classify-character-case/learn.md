## Pattern

Range check: compare a value with the two ends of a run, instead of with everything inside it.

## Key insight

The capitals have codes in one unbroken run, and so do the small letters. Two comparisons with the ends settle a whole run.

## Questions that lead there

1. Show `question`. What are the three groups, and which one is hardest to list?
2. If code can only compare two characters, how could you find out whether `k` is a small letter? Show `letter-by-letter`, then step through it.
3. How many comparisons did `k` take? How many would `#` take?
4. Show `two-runs` at its start. How are the capitals placed in the grid? And the small letters?
5. If a character comes after `Z`, which capitals do you still have to try?
6. So which two comparisons tell you that a character is a capital? Step through `two-runs`.
7. What sits between `Z` and `a`? Show `between-the-runs`, then step through it.
8. What is left when both checks fail?

## Traps

- **Leaving out the last letter.** Stopping just before z gives z the answer -1. Ask whether z itself is a small letter. Let them run `lower-z`.
- **Leaving out the first letter.** Starting just after A gives A the answer -1. Let them run `upper-a`.
- **One wide check from A to z.** Ask what comes right after capital Z. Let them run `after-upper`.
- **Treating "not uppercase" as lowercase.** A digit is neither. Let them run `digit-zero`.

## Prerequisites

- Comparing two characters in your language.
- `if` statements and returning early.
