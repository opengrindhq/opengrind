You get two lists of lowercase words: `words_container` and `words_query`.

For each query, find the container word that shares the longest ending with it. The shared ending is the run of final letters the two words have in common. For example, `sing` and `ring` share `ing`. If the last letters differ, the shared ending is empty.

- When several container words tie on the longest shared ending, pick the shortest of them.
- If several are still tied, pick the one that comes first in `words_container`.

So every query has an answer. When no container word shares any ending with it, all of them tie, and the shortest one wins.

<figure data-figure="question"></figure>

Return a list whose entry i is the index, counting from 0, of the container word chosen for query i. The same word may appear more than once in either list.

## Constraints

- `1 <= words_container.length, words_query.length <= 10^4`
- `1 <= words_container[i].length <= 5 * 10^3`
- `1 <= words_query[i].length <= 5 * 10^3`
- Every word uses only lowercase English letters.
- The total length of the container words is at most `5 * 10^5`.
- The total length of the query words is at most `5 * 10^5`.
