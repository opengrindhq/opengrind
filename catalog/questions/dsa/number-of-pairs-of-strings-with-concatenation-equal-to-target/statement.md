You get `nums`, a list of strings, and a string `target`. All of them are made only of digits.

Count the ordered pairs of different positions `(i, j)` where `nums[i]` followed directly by `nums[j]` spells `target`. Return that count, or 0 when no pair works.

Order matters: `(i, j)` and `(j, i)` are two pairs. A position can't pair with itself, but texts can repeat, and two positions holding the same text can form a pair.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i].length <= 100`
- `2 <= target.length <= 100`
- Every character of `nums[i]` and of `target` is a digit
- No `nums[i]` and no `target` has a leading zero
