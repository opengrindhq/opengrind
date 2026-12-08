## Pattern

Compare two strings position by position, and stop as soon as the answer is known.

## Key insight

A swap changes at most two positions. So the strings must be equal already, or differ in exactly two places where the letters cross over. Anything else needs more than one swap.

## Questions that lead there

1. What does one swap change in a string? How many positions can it touch?
2. If the strings are equal already, does a swap need to happen at all?
3. If exactly one position differs, can any single swap fix it?
4. If two positions differ, what must the letter at each one be for a swap to fix both?
5. How many differences can you afford before you know the answer is no?
6. Do you need to store every position, or only the first two?

## Traps

- **Counting the differences only.** Ask: "Would one swap turn ab into cd?" Let them run `unpaired-pair`.
- **Forgetting the equal case.** Ask what the rule says for two strings that already match. Let them run `all-equal-same`.
- **Checking only one side of the crossing.** Ask whether ab can become ca when only one of the two letters reappears. Let them run `half-crossed`.
- **Ignoring a third difference.** Ask what happens if the first two differences cross over but a third position also differs. Let them run `crossed-plus-third`.

## Prerequisites

- Indexing into strings and comparing letters.
- Reasoning about what one swap can change.
