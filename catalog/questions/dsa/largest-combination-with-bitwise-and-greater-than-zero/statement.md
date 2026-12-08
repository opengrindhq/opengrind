The bitwise AND of a list of numbers is the bit-by-bit AND of all of them. A bit is 1 in the result only when it is 1 in every number. The AND of a single number is the number itself.

You are given a list of positive whole numbers, `candidates`. A combination is any non-empty set of these entries. Repeated values count as separate entries.

Return the size of the largest combination whose bitwise AND is greater than 0.

## Constraints

- `1 <= candidates.length <= 10^5`
- `1 <= candidates[i] <= 10^7`
