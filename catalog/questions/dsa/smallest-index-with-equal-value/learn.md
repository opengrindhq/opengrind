## Pattern

A single scan that stops at the first hit.

## Key insight

The remainder of `i` divided by 10 repeats every ten indexes, so each index needs only one small comparison. The first index that passes is the answer, so the scan can stop there.

## Questions that lead there

1. For index 13, what is the remainder when divided by 10? For index 23?
2. Can a later index be the answer if an earlier one already matches?
3. What should the scan return when it reaches the end without a match?
4. Does index 0 need any special care?
5. If two indexes match, which one does the question want?

## Traps

- **Stopping at ten.** Ask: "Does the remainder only matter for the first ten indexes?" Let them run `wrap-to-ten`.
- **Starting from one.** Ask: "Could index 0 be a match?" Let them run `skip-zero-trap`.
- **Keeping the last match.** Ask: "Which of several matches is the smallest?" Let them run `last-match-trap`.

## Prerequisites

- The remainder operation, and what it returns for numbers below and above 10.
- Scanning a list in order.
