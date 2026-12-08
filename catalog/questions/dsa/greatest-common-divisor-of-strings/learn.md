## Pattern

Test a candidate by building it back up, and let the lengths decide the answer.

## Key insight

Two strings are repetitions of one common piece exactly when joining them in either order gives the same text. The longest such piece has the greatest common divisor of the two lengths as its length.

## Questions that lead there

1. Which short strings can build ABABAB, and which can build ABAB?
2. If a piece builds both strings, what happens to the length of each string?
3. Why is a shared start not enough? Find two strings with a shared start and no shared piece.
4. What does joining the two strings in both orders tell you?
5. Once you know a common piece exists, how do you find the longest one from the two lengths?

## Traps

- **Shared start only.** Ask whether the common prefix has to fill each string exactly. Let them run `prefix-not-divisor`.
- **Same length, different letters.** Ask what the lengths alone can and cannot tell you. Let them run `same-length-mismatch`.

## Prerequisites

- Repeating a string in code.
- Greatest common divisor by the Euclidean method.
