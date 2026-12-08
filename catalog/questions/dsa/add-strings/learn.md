## Pattern

Column addition on two numbers stored as text, carrying from one column to the next.

## Key insight

Each column needs only its two digits and the carry from the column to its right. A carry is never more than one, so the whole state is one number. Work from the right, because that is where the carries start.

## Questions that lead there

1. How do you add 95 and 5 on paper? Which column starts the carry?
2. Which end of the strings do you start from, and why?
3. What is the largest value one column can produce, and what do you pass on?
4. What happens when one string runs out before the other?
5. What is left over after both strings are finished?

## Traps

- **Stopping at the shorter string.** Ask: "What happens to the extra digits of the longer string?" Let them run `uneven`.
- **Dropping the last carry.** Ask: "What does the carry out of the leftmost column become?" Let them run `final-carry`.
- **Every column carries.** Ask what 999 plus 1 needs, and check that a new digit is added at the front. Let them run `nines-carry`.

## Prerequisites

- Strings as sequences of characters, and indexing from the end.
- Integer division and remainder by ten.
