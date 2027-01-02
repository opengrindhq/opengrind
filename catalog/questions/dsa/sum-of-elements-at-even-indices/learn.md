## Pattern

One pass over an array that visits only the indices that count. When those indices are evenly spaced, the loop can jump from one to the next.

## Key insight

Even and odd indices take turns. So the next even index is always two places on, and the one jumped over is odd. Starting at index 0, the jumps land on every even index once.

## Questions that lead there

1. Show `question`. Which elements count here, and why is the 5 one of them?
2. Does it matter whether the element itself is even?
3. What is the plainest loop that gives the right answer? What does it ask at every index?
4. How often is the answer to that question no?
5. You are at index 0. Where is the next index that counts? And the one after that?
6. Show `even-only`, then step through it. What does each jump pass over?
7. Why can a jump never pass over an even index?
8. When should the loop stop? Try an array of five elements, then an array of four.
9. Show `stops-short`, then step through it. Which element is missing from the total, and why?
10. Could any solution leave out one of the elements at even indices?

## Traps

- **Stopping one short.** Ask: "With five elements, what is the last index, and is it even?" Let them run `odd-length-threes`.
- **Starting at index 1.** Ask which indices that loop lands on. Let them run `odd-positions-trap`.
- **Testing the element, not the index.** Ask: "Is it the element that has to be even, or the place where it sits?" Let them run `rising`.
- **Leaving out index 0.** Ask what 0 divided by 2 leaves over. Let them run `mostly-zero`.

## Prerequisites

- A loop over an array by index, and where it stops.
- Indices that start at 0.
- Even and odd numbers, and the remainder after dividing by 2.
