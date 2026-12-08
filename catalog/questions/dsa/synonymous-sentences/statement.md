You are given a list of synonym pairs and a sentence. The pairs come flat: `pairs[0]` and `pairs[1]` are synonyms of each other, `pairs[2]` and `pairs[3]` are synonyms, and so on. Synonyms are direct only: a word can be swapped for the words it is paired with, and nothing further. A word may appear in more than one pair, and a pair may appear more than once.

A new sentence is made by going through the words of `sentence` one at a time. Each word is either kept as it is or replaced by one of its synonyms. Each position is chosen on its own. A sentence that keeps every word unchanged is one of the results.

Return every different sentence that can be made. Join the words of each sentence with single spaces, and return the sentences sorted in lexicographic order. A sentence that can be made in more than one way is returned once.

## Constraints

- `pairs` has an even length 2N, with `1 <= N <= 8`
- `sentence` has between 1 and 8 words
- Every word uses only lowercase English letters and has length at most 10
