## Pattern

Cutting a sequence into short pieces, where each piece is checked on its own and earlier answers are reused.

## Key insight

Every piece has length two or three. So a new prefix only depends on the prefixes two or three places before it. Store whether each prefix can be cut, and each new one costs a constant amount of work.

## Questions that lead there

1. How long can one piece be? What does that say about the last piece?
2. Suppose you already know which shorter prefixes can be cut. Which of them decide the next one?
3. Is there ever a reason to look back further than three places?
4. What would you store for each prefix, and in what order would you fill it in?
5. Once every prefix has an answer, how do you read off the one you need?

## Traps

- **Taking the triple first.** Ask: "If the first three form a piece, is the rest always cuttable?" Let them run `greedy-trap`.
- **Any rising triple.** Ask what "rising by one" means for `1, 3, 5`. Let them run `loose-run-trap`.
- **Stopping at the first good cut.** Ask whether a cut that works for the start always leaves a good rest. Let them run `greedy-trap-two`.
- **Steps of one in any direction.** Ask which way the third value has to go. Let them run `up-then-down`.

## Prerequisites

- Arrays and index arithmetic.
- Filling a table in order, one entry per prefix.
