## Pattern

Build the answer from the front, smallest choice first, and keep a choice only if the rest can still be finished.

## Key insight

The letters not placed yet are the ending. So the rule for that ending depends only on how many of each letter are left, not on their order.

## Questions that lead there

1. Show `question`. What are all the endings of `aabb`, and which one breaks the rule?
2. How would you find the answer with no cleverness? Show `endings`, then step through it.
3. In `aaabbb` with `k = 2`, how early could you have known it fails?
4. You have placed `aaa`. What do you know about the ending, before choosing its order?
5. So what do you need to remember about a half-built string? The letters in it, or only the counts left?
6. Let a row be the `a` left and a column the `b` left. Where do we start, and where do we want to end?
7. When can a cell be finished? Show `finishable`, then step through it.
8. Now that every cell we need has an answer, how do you pick each letter? Show `build`, then step through it.
9. At the third letter, why is `a` refused and `b` taken?
10. If the gap is within `k` and `k` is at least 1, can you ever get stuck? Try placing the letter with the most left.

## Traps

- **Skipping the whole string.** It is a suffix too. Let them run `lead-heavy-trap`, where the answer is `"-1"`.
- **Forgetting letters that have run out.** They count as zero. Comparing only the letters present returns "aabb" on `example-1`.
- **Sorting and stopping there.** The sorted string is smallest, but its ending may hold one letter only. Let them run `pairs-k1`.
- **Checking the letters placed, not the letters left.** The rule is about endings. Let them run `max-length-k1`. The answer starts "abab", and counting the letters placed gives "abcd".

## Prerequisites

- Counting letters in a string.
- Recursion, and remembering the answers it has already worked out.
- Dictionary order of strings.
