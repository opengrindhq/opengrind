You get a list of dictionary words and one query string. Decide whether the query is spelled correctly, and if not, suggest words.

If the query is exactly one of the dictionary words, return an empty list. Nothing needs fixing.

Otherwise, find the longest prefix of the query that is also the start of at least one dictionary word. Return every dictionary word that starts with that prefix. If not even the first letter of the query starts any word, return an empty list.

Dictionary words are distinct. Matching is case-sensitive, so `A` and `a` are different letters. The order of the returned words does not matter.

<figure data-figure="question"></figure>

## Constraints

- `1 <= dictionary.length <= 10^5`
- `1 <= dictionary[i].length <= 20`
- `1 <= query.length <= 20`
- Every string uses only letters and digits.
