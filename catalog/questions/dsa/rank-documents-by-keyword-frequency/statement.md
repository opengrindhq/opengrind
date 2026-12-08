You get a list of documents and a list of keywords. Each document is a string of lowercase words separated by single spaces. A document may be empty.

The score of a document is how many of its words are keywords. Only whole words count: a keyword that is part of a longer word does not.

Return the indices of the documents ordered by score, highest score first. Documents with equal scores keep their original order, lowest index first.

## Constraints

- `1 <= documents.length <= 10^4`
- each document is lowercase letters `a` to `z` with single spaces between words, no leading or trailing space; a document may be empty
- the total number of words across all documents is at most `2 * 10^5`
- `1 <= keywords.length <= 10^3`
- keywords are distinct, non-empty, and made of lowercase letters `a` to `z`
