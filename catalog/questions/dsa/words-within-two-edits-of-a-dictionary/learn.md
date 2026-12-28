## Pattern

Compare every pair of words position by position, count the differences, and stop as soon as the answer is known.

## Key insight

A change replaces one letter and moves nothing. So the fewest changes between two words is the number of positions where they differ. A third difference ends a pair, and one pair that fits ends the search for a query word.

## Questions that lead there

1. Show `question`. Pick one query word and one dictionary word. How many changes turn one into the other?
2. How did you find that number? Did you have to try any changes?
3. Two words differ at one position. Can a change somewhere else fix it?
4. So what does counting the differences tell you? Show `count`, then step through the first query word.
5. It ends with two differences. Is that within the limit?
6. Step through the second query word. Why is its last letter never read?
7. A query word fails against one dictionary word. What do you know about the others?
8. And if it fits one? Is there any reason to go on? Show `walk`, then step through it.
9. Which cells of the table are crossed out, and why is that safe?
10. How many letters could we read at most, with 100 words in each list and 100 letters in each word?

## Traps

- **Refusing a pair with exactly two differences.** Ask: "The limit is at most two. Is two allowed?" Let them run `exactly-two-edits`.
- **Adding a query word once for each fit.** Ask: "If a word is close to three dictionary words, how often should it appear?" Let them run `stone-and-stare`.
- **Counting shared letters and ignoring where they are.** Ask: "Pale and play share three letters. How many changes do they need?" Let them run `example-1`.
- **Giving up after the first dictionary word.** Ask: "Does failing against one word rule out the next one?" Let them run `example-4`.
- **Carrying the count over to the next dictionary word.** Ask: "Where should the count start for a new pair?" Let them run `example-4`.

## Prerequisites

- Loops inside loops, and leaving one early.
- Reading two strings together, position by position.
