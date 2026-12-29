Count the copies of each letter in a string. Letters that don't appear aren't counted.

A string is k-special when its largest letter count minus its smallest letter count is at most `k`. The empty string is k-special.

<figure data-figure="question"></figure>

Given `word` and `k`, delete the fewest characters that make `word` k-special. You may delete any characters, including every copy of a letter. Return how many characters you deleted.

## Constraints

- `1 <= word.length <= 10^5`
- `0 <= k <= 10^5`
- `word` contains only lowercase English letters.
