## Pattern

One pass over every entry, adding its part to a score kept for its document in a hash map, then a sort with a tie-break.

## Key insight

An entry already names its document and its rank. So nothing has to be searched for: each entry adds its own part to its document's score, once.

## Questions that lead there

1. Show `question`. `A` is second in two lists and `C` is first in one. With k at 3, what does each of them score?
2. How would you work out every score with no cleverness at all? Show `search`, then step through it.
3. How many of those searches found nothing? How much of a list does such a search read?
4. How many searches would two lists of the same 100,000 IDs need, and how long is each one?
5. Point at one entry in a list. What does it already tell you, without any searching?
6. So what could you do with each entry as you read it? Show `collect`, then step through it.
7. Some cells stay blank to the end. Why does the code need nothing for them?
8. How do you find a document's score so far without looking through all the scores?
9. The scores are final. What decides between two documents with the same score? Show `order`.
10. The loop gives you positions from 0. What happens if you use them as ranks? Show `ranks-from-zero`.

## Traps

- **Ranks from zero.** Ask: "What rank does the first document in a list have?" Let them run `rank-offset-trap`.
- **Sorting by score alone.** Ask: "Two documents score the same. Which one comes first, and does your sort know that?" Let them run `ties-at-each-rank`, where three documents tie at every rank.
- **Keeping only the best rank.** Ask: "Should two second places count for more than one?" Let them run `example-4`, where a score from the best rank alone puts A last.
- **Adding up ranks, lowest first.** Ask: "What does a document that is missing from a list add to that sum, and does that help it or hurt it?" Let them run `example-1`.

## Prerequisites

- Reading and updating a hash map by key.
- Sorting by one value, then by a second one on a tie.
- Fractions: a larger number below the line makes a smaller fraction.
