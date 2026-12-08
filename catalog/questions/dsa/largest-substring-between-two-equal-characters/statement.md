Given a string s of lowercase English letters, look at every pair of positions i and j with i less than j, where the letters at those positions match. The characters strictly between the two positions form the gap of that pair, and the gap's length is j minus i minus 1. An empty gap has length 0.

Return the length of the longest gap over all such pairs. If no letter appears twice, return -1.

## Constraints

- 1 <= s.length <= 300
- s contains only lowercase English letters.
