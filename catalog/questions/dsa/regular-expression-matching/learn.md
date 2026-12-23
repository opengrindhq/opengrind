## Pattern

Match two strings from the left, where a star gives a choice: skip it, or take one more letter and stay. Then keep each answer in a table (dynamic programming).

## Key insight

You never need to guess how many letters a star takes. It can only stop now or take one more letter, and either way the same question is left, on less text or less pattern. Only what is left matters, not the choices that led there, so each pair of positions is worked out once.

## Questions that lead there

1. Show `question`. What can each kind of character in the pattern match?
2. For the pattern `a*a` and the text `aaa`, what if the star takes all it can? Show `greedy`, then step through it.
3. Standing at a star, what are the only two things it can do next?
4. After each of those, what is left of the text, and what is left of the pattern?
5. Show `every-choice`, then step through it. Why does skipping fail the first two times and work the third?
6. Both strings have run out. What is the answer? What if only the pattern has?
7. For the pattern `a*a*` and the text `ab`, find two ways to reach the same pair of positions. Does the answer depend on the way?
8. How many different pairs of positions are there?
9. Which cells must be filled before this one? Show `table`, then step through it.
10. Why does the last row, with no text left, still need filling?

## Traps

- **Greedy star.** Ask: "If the star takes every a, what is left for the last a in the pattern?" Let them run `star-needs-backtrack`.
- **Star that must match nothing.** Ask: "What if the letter before the star is not in the text at all?" Let them run `star-zero-copies`.
- **Stopping at the end of the pattern.** Ask: "The pattern is used up. Is the text?" Let them run `text-left-over`.
- **Same letter for a dot and star.** Ask: "Must `.*` match the same letter each time?" Let them run `dot-star-all`.

## Prerequisites

- Recursion, and the idea of a smaller version of the same question.
- A grid of true and false values.
- Counting how often the same work repeats.
