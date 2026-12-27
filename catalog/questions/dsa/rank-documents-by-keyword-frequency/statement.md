You get a list of texts, `documents`, and a list of words, `keywords`.

The score of a document is how many of its words are keywords. A keyword that appears twice in a document counts twice. Only whole words count, so a keyword inside a longer word adds nothing.

<figure data-figure="question"></figure>

Return the indices of all the documents, highest score first. When two documents have the same score, the one with the lower index comes first.

## Constraints

- `1 <= documents.length <= 10^4`
- Each document holds words of lowercase English letters, with one space between words and none at either end. A document may be empty.
- All the documents together hold at most `2 * 10^5` words.
- `1 <= keywords.length <= 10^3`
- The keywords are all different. Each is made of lowercase English letters and is not empty.
