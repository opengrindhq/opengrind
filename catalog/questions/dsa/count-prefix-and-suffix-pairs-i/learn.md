## Pattern

Test every pair of items with one simple check, and count the pairs that pass.

## Key insight

Each pair needs only one test: does the later word start with the earlier one and end with it? The lists are short, so trying every pair is fast enough.

## Questions that lead there

1. How many pairs are there for 50 words?
2. For two words, what must be true before the earlier one counts?
3. Can a word start another word without also ending it?
4. Should a word be paired with itself? What does a pair need?
5. How much work does one pair's check take, given that words are at most 10 letters?

## Traps

- **Checking only the start.** Ask: "Can a word start another word and not end it?" Let them run `prefix-only-trap`.
- **Comparing only neighbours.** Ask: "Must the two words of a pair sit next to each other?" Let them run `gap-trap`.
- **Checking only the end.** Ask: "Can a word end another word and not start it?" Let them run `suffix-only-trap`.
- **Mixing up which word is tested.** The earlier word must be the shorter one being matched. Let them run `order-trap`, where the later word is the short one.
- **Matching in the middle.** Starting and ending are not the same as appearing inside. Let them run `middle-trap`.

## Prerequisites

- Nested loops over positions.
- String prefix and suffix checks.
