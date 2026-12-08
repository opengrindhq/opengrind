## Pattern

Two pointers moving through two strings in the same direction, where one pointer only moves when the letters match.

## Key insight

The letters of `t` that are already in `s` must come first and in order. So one pass over `s` can match them greedily: take each letter of `t` as soon as `s` offers it. Whatever is left unmatched at the end is what must be appended.

## Questions that lead there

1. Where do the added letters go? Which part of `t` can `s` already supply?
2. Is the part of `t` that `s` supplies a prefix, a suffix, or any group of letters?
3. Can a letter of `s` that you have already passed still help a later letter of `t`?
4. If you tried every prefix of `t` against `s`, how much work would that be?
5. When should the pointer into `t` move, and when should it stay put?
6. What is the answer when the pointer reaches the end of `t`?

## Traps

- **Presence without order.** Ask: "Could every letter of t be in s and still not fit?" Let them run `order-trap`.
- **Moving on every letter.** Ask: "What should the pointer into t do when the letter from s does not match?" Let them run `one-letter-s`.
- **Matching from the back.** Ask: "Which end of t must be matched first?" Let them run `suffix-trap`.
- **Equal letters.** Ask: "How many letters of t does an all-a string of s cover?" Let them run `all-equal-letters`.

## Prerequisites

- Two pointers moving through an array in the same direction.
- What a subsequence is, and how to check one by scanning.
- Greedy choices: taking the first valid match, and why it is safe here.
