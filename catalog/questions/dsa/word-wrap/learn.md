## Pattern

Choose where each line ends, working from the end of the list so each choice depends only on what comes after.

## Key insight

Once the cheapest cost for the words after a break is known, a line that starts before that break adds only its own cost. So each start point can be priced from the start points after it.

## Questions that lead there

1. How many ways are there to cut 300 words into consecutive lines? Is trying each one a good plan?
2. Suppose you know the cheapest cost for the words after some break. What does one more line cost you?
3. Which start points need which others? Can you price the start at word 0 before the start at word 5?
4. Where can you begin, and what is the cost of having no words left?
5. Does the last line need any special treatment?

## Traps

- **Packing every line as full as possible.** Ask whether a shorter first line could leave a much better next line. Let them run `greedy-trap`.
- **Forgetting the space between words.** Ask how much room is left on a line holding two words of length two, once the space between them is counted. Let them run `spacing-trap`.

## Prerequisites

- Filling a table entry by entry, from the end back to the start.
- Counting a line's length with one space per word.
