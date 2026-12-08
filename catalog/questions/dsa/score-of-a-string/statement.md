Every lowercase word has a score. Look at each pair of letters that stand next to each other in the word. For each pair, measure how far apart their character codes are, ignoring which letter comes first. The score is the sum of those distances.

Given a string `s`, return its score.

## Constraints

- `2 <= s.length <= 100`
- `s` contains only lowercase English letters.
