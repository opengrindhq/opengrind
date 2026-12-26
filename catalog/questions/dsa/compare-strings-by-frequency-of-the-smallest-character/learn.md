## Pattern

Count once, answer many. Tally the items by a value with a small range, then add up the tally so that each query is one look.

## Key insight

A word's count of its smallest letter doesn't depend on the query, so work it out once. Every count is between 1 and 10. So a tally with a slot for each count holds all we need. Added up from the top, it gives how many words have a count above `k`, for every `k`.

## Questions that lead there

1. Show `question`. To compare `hello` with `aaa`, what do you need to know about each of them?
2. What is the smallest letter in `ba`? Show `one-number`, then step through it.
3. For one query, how many words do you look at? Show `every-pair`, then step through it.
4. Compare the rows of `every-pair`. What do we work out again for each query?
5. A string has at most 10 letters. How many different counts can there be?
6. If two words have the same count, does any query treat them differently? Show `fill`, then step through it.
7. A query has count 2. Which slots of the tally do you add up? Is slot 2 one of them?
8. You know how many words are above 3. What do you add to get how many are above 2? Show `add-up`, then step through it.
9. How does a query get its answer now? Show `read-off`, then step through it.
10. How many times is each string read, and what does that make the cost?

## Traps

- **Counting ties.** Ask whether a word with the same count as the query is bigger. Let them run `one-tie`.
- **Counting the first letter.** Ask for the smallest letter of "bab". Let them run `first-letter-trap`.
- **Leaving out the slot for 10.** Ask for the count of a word with ten equal letters. Let them run `longest-count`.
- **Adding up from the wrong end.** Going up from slot 1 gives the words with a smaller count. Let them run `example-1`.

## Prerequisites

- Counting how often a letter appears in a string.
- A list used as a tally, with a small number as the position.
- Adding numbers up one after another.
