You are given a list of `phrases`. Each phrase is one or more lowercase words, with one space between words.

Two phrases can be merged when the last word of one is the first word of the other. The merged phrase is the first one followed by the second, with the shared word written once. So `red fox` and `fox trot` give `red fox trot`.

<figure data-figure="question"></figure>

Return every different merged phrase once, in dictionary order. Return an empty list if no two phrases can be merged.

- The two phrases must be at different positions in the list, and either one can come first.
- A phrase never merges with itself. The same text can appear at two positions, and those count as two phrases.

## Constraints

- `1 <= phrases.length <= 2000`
- Every phrase has 1 to 5 words.
- Every word has 1 to 8 lowercase English letters.
