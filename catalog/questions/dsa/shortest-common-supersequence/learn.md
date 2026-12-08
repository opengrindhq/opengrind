## Pattern

Two words, and an answer that must hold both of them in order. The shortest answer comes from sharing as many letters as possible, so the question is about the longest shared run.

## Key insight

The shortest answer has the length of both words minus the longest run they can share in order. A table of shared runs for every pair of tails tells you which letter to write at each step.

## Questions that lead there

1. If the two words share no letters at all, how long is the shortest answer?
2. A letter shared by both words can be written once. What has to be true for two letters to be shared?
3. Pick the first letter of each word. If they match, what can you say about the shortest answer?
4. If they don't match, which one should you write first, and how can you tell?
5. Once you know the answer for every pair of tails, how do you build the answer from the front?
6. How many pairs of tails are there, and how long does each one take to fill in?

## Traps

- **Writing both letters on a mismatch.** Ask: "Could one of those letters match a later letter in the other word?" Let them run `trap-cat-act`.
- **Joining at the largest overlap.** Ask: "Must the shared letters sit at the place where the words meet?" Let them run `trap-abc-xbc`.
- **Missing the leftovers.** A word can run out first, and the rest of the other word must still be added. Let them run `short-inside-long`.

## Prerequisites

- Two-dimensional tables filled in a fixed order.
- Subsequences: letters kept in their original order.
- Building an answer by making one choice at a time.
