## Pattern

Work on pieces of the string. Each piece's answer comes from smaller pieces inside it, so the answer for the whole string is built up from the inside out.

## Key insight

Matching outer letters cost nothing: the piece inside them needs the same work as before. A mismatch costs one insertion, and you may add the letter on either side, so take the cheaper of the two pieces left after dropping one end.

## Questions that lead there

1. What does a two-letter string need, if the letters differ? If they match?
2. Take a longer string. If its first and last letters match, what is the cost of the inside?
3. If they differ, what does one insertion do, and which pieces are left to look at?
4. Which pieces must be solved before a longer piece can be solved?
5. In what order can you visit the pieces so that each is solved after the ones it needs?

## Traps

- **Paying on one side only.** Ask: "For `needs-one-letter`, which side should the extra letter go on?" Let them run `needs-one-letter`.
- **Counting a palindrome that is a run.** Ask: "Can the letters you keep skip some letters in between?" Let them run `gap-palindrome`.
- **Greedy choice from one end.** Ask: "Does the side you pay on change the count?" Let them run `skip-the-middle`.

## Prerequisites

- Two-dimensional arrays and filling them in a sensible order.
- Recursion, and why a repeated subproblem is worth remembering.
