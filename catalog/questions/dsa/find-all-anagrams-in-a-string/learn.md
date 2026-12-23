## Pattern

A sliding window of fixed length, where what counts is how many of each letter it holds and not their order.

## Key insight

When the stretch moves one place, one letter comes in and one goes out. So its counts are updated in constant time, and equal counts mean a match.

## Questions that lead there

1. Show `question`. How long must a matching stretch be?
2. How many stretches of that length does `s` have?
3. How can you compare a stretch with `p` when the order may differ? Show `sort-stretches`, then step through it.
4. Is there something simpler than the sorted letters that also ignores order? Show `count-stretches`, then step through it.
5. Its second stretch has both letters of `p`. Why isn't it a match?
6. Look at the orange letters in the grid. Which letters did we count again, and why?
7. When the stretch moves one place, which counts change? Show `slide`, then step through it.
8. What happens to the counts when the letter coming in is the same as the one going out?
9. Why do we go on after a match?
10. Does the time to compare two tallies grow with the strings?

## Traps

- **Matching only which letters are there.** Ask: "If p has two of a letter, is a stretch with one of them a match?" Let them run `trap-same-set`.
- **Missing the last start.** Ask what the largest starting index is that still leaves room for p. Let them run `trap-last-start`.
- **Counting each stretch from zero.** Ask how much of the stretch changes in one move. Let them run `large-repeat`, which is too slow that way in Python.
- **Taking out the wrong letter.** It sits just before the new start, not at it. Ask them to name both positions for one move.
- **Stopping at the first match.** Let them run `all-same-letter`, where every start matches and the matches overlap.
- **p longer than s.** Ask how many stretches there are then. Let them run `pattern-longer-than-text`.

## Prerequisites

- Counting letters with an array or a map.
- Two indices that move through a string together.
- Comparing two tallies for equality.
