You get several ranked lists. Each list holds document IDs, best first, so the ID at position 1 is ranked first in that list.

For each document, its fused score is the sum, over every list it appears in, of 1 / (`k` + `rank`), where `rank` is its 1-based position in that list. A document that is missing from a list adds nothing for that list. Compute scores in ordinary double precision, adding the lists in the order given, and treat two scores as equal only when the doubles are identical.

Return every document that appears in any list, sorted by fused score from highest to lowest. Documents with equal scores come in ascending order of their IDs, comparing characters by code point.

## Constraints

- `1 <= rankings.length <= 20`
- each list holds at most 100,000 IDs, and no ID repeats within one list
- the total number of IDs across all lists is at most 200,000
- each ID is a string of at most 20 characters, it is not empty, and it uses only characters up to U+FFFF
- `1 <= k <= 1000`
