You get several ranked lists of document IDs. Each list has its best document first, so the ID at position 1 has rank 1. Merge them into one ranking.

<figure data-figure="question"></figure>

A list that holds a document adds `1 / (k + rank)` to that document's score, where `rank` is its position in that list, counted from 1. A list that doesn't hold it adds nothing. The document's **fused score** is the sum over all the lists.

Return the ID of every document that appears in any list, once each, from the highest fused score to the lowest. Documents with equal scores come in ascending order of ID, comparing characters by code point.

Compute scores in ordinary double precision and add the lists in the order given. Two scores are equal only when the doubles are identical.

If every list is empty, return an empty list.

## Constraints

- `1 <= rankings.length <= 20`
- A list can be empty. It holds at most 100,000 IDs, and no ID repeats within one list.
- All the lists together hold at most 200,000 IDs.
- Each ID has 1 to 20 characters, all up to U+FFFF.
- `1 <= k <= 1000`
