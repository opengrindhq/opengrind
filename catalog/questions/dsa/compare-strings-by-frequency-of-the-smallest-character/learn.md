## Pattern

Count once, answer many. Put each item into a small set of buckets, then answer each query from the bucket totals instead of scanning the items again.

## Key insight

Each string has a count between 1 and 10, so there are only 10 possible answers to compare. Count the words for each value, then a running total from the top gives the number of words with a bigger value. A query then needs one lookup.

## Questions that lead there

1. For one query, how many words do you have to look at? What does that cost across all queries?
2. What is the same for every query, and so could be worked out once?
3. How many different count values can a string have, given the length limit?
4. If you know how many words have each count, how do you get the number that are bigger than a value?
5. Should a word that ties with the query be counted? Which way does the running total go?

## Traps

- **Counting ties.** The statement asks for bigger counts only. Let them run `one-tie`.
- **A tally with no room for 10.** A string can have 10 copies of its smallest letter. Let them run `longest-count`.
- **Using the first letter.** The smallest letter is not always first. Let them run `first-letter-trap`.

## Prerequisites

- Counting the occurrences of a character in a string.
- Building a tally array indexed by a small number.
- Running totals taken in both directions.
