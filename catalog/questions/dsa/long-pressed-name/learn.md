## Pattern

Match two strings from the front, where a letter may repeat in the typed text.

## Key insight

Read the typed text one letter at a time. A typed letter either matches the next name letter, or it repeats the letter just before it. Any other letter means the answer is no. Matching the next name letter as soon as it appears is safe, because the rest of a run of equal letters can only be repeats.

## Questions that lead there

1. For the name "ll", which typed texts are fine? Which are not?
2. When a typed letter differs from the letter before it, what must it match?
3. Can you check the name and the typed text in one pass, each with its own position?
4. What should happen when the name runs out but the typed text still has letters?
5. What would go wrong if you only compared how often each letter appears?

## Traps

- **Comparing letter counts only.** Ask: "Does the order of the letters on screen matter?" Let them run `same-letters-other-order`.
- **Accepting a stray letter at the end.** Ask: "Could an extra o at the end be a held key?" Let them run `trailing-letter`.
- **Forgetting that a double letter needs two typed letters.** Ask: "How many typed letters does a double l in the name need?" Let them run `double-letter-once`.
- **Treating the first screen letter as a repeat.** Ask: "Can the very first letter on screen be a repeat of anything?" Let them run `wrong-first-letter`.

## Prerequisites

- Walking two strings with an index in each.
- Reasoning about runs of equal letters.
