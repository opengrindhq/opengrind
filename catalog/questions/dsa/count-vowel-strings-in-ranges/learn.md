## Pattern

Prefix sums: store the total before every position once, then answer any range as one total minus another.

## Key insight

Whether a word counts does not depend on the query, so test each word once and keep a running count. The count in a range is the count up to its end minus the count before its start.

## Questions that lead there

1. Show `question`. How do you decide whether one word counts? Do you need the other words?
2. How would you answer one query with no cleverness? Show `every-scan`, then step through the first line.
3. Step through the second and third lines. What is being done again?
4. How many tests is that for 100,000 long queries on 100,000 words?
5. Suppose each word is tested only once. What could you store so that a query adds up nothing? Show `build`, then step through it.
6. Take index 4 in the running counts. Which words does that entry cover? Is the word at index 4 one of them?
7. For the query from 1 to 3, which entry covers every word up to index 3? What does it count that you don't want?
8. Which entry holds exactly that extra part? Show `subtract`, then step through it.
9. What happens when a query starts at index 0?
10. What if you read the entry at r, not the one after it? Show `stops-early`, then step through it.

## Traps

- **Checking only the first letter.** Ask: "Does a word that starts with a vowel and ends with a consonant count?" Let them run `starts-only-trap`.
- **Reading the entry at r.** Ask: "Does that entry include the word at r?" Let them run `right-end-trap`.
- **No zero in front.** Ask: "What comes before a range that starts at index 0?" Without that first entry there is nothing to take away. Let them run `right-end-trap` on this version too.
- **Asking for two separate letters.** Ask: "What are the first and last letters of a one-letter word?" Let them run `single-vowel-word`.

## Prerequisites

- Arrays and a single pass over them.
- Reading the first and last letter of a string.
- Ranges with both ends included.
