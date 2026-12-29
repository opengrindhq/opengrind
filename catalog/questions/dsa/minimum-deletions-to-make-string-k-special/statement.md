A string's letter counts are the number of copies it has of each letter. A letter with no copies left in the string has no count and takes no part.

A string is k-special when its largest letter count minus its smallest letter count is at most `k`. The empty string is k-special.

<figure data-figure="question"></figure>

Given `word` and `k`, delete the fewest characters that make `word` k-special. You may delete any characters, including every copy of a letter. Return how many characters you deleted.

## Constraints

- `1 <= word.length <= 10^5`
- `0 <= k <= 10^5`
- `word` contains only lowercase English letters.
