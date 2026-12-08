You get a list of candidate numbers and a target number. Find every set of candidates whose values add up to exactly the target.

Each candidate can be used at most once in a set. Two candidates with the same value are still two different candidates, so they can both be used. But the answer must not contain the same set of values twice.

Return every distinct set as a list of values in non-decreasing order. The sets can come back in any order. If no set reaches the target, return an empty list.

## Constraints

- `1 <= candidates.length <= 100`
- `1 <= candidates[i] <= 50`
- `1 <= target <= 30`
