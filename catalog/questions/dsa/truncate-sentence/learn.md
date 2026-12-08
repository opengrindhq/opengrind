## Pattern

Walk a sequence from the left, counting markers, and stop at a chosen marker.

## Key insight

Each space ends one word. The k-th space is therefore the boundary after the k-th word, and the answer is everything before it.

## Questions that lead there

1. Where does each word end in the sentence?
2. How can you tell that you have passed k words without splitting the sentence into a list?
3. Once you reach the end of the k-th word, which part of the sentence do you keep?
4. For k of one, which space do you stop at, and is there one?
5. What should you return if the sentence has fewer spaces than k?

## Traps

- **Keeping one word too few.** Ask: "Which space ends the k-th word?" Let them run `first-only`.
- **Dropping the last word when k is the word count.** Ask what the answer should be when nothing is cut. Let them run `whole-line`.

## Prerequisites

- Walking a string with an index.
- Counting events in a loop.
