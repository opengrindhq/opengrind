A string's letter counts are the number of times each letter appears in it. A letter that is gone from the string entirely has no count and takes no part.

Call a string k-special when its largest letter count minus its smallest letter count is at most `k`. The empty string is k-special.

Given `word` and `k`, delete the fewest characters that make `word` k-special. Return how many characters you deleted. You may delete any characters, so you can remove a letter completely if that is cheapest.

## Constraints

- `1 <= word.length <= 10^5`
- `0 <= k <= 10^5`
- `word` contains only lowercase English letters.
