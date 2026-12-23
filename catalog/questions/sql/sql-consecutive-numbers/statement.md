A ferry company counts the people on board at regular points. Each row of `ferry_headcounts` is one headcount:

- `head_id` numbers the headcounts, and every row has its own. If a number is missing, no headcount was recorded there.
- `passengers` is the number of people counted. It is never NULL, and many rows can hold the same number.

Find every number of passengers that was counted in at least three headcounts in a row. Headcounts are in a row when each `head_id` is exactly 1 more than the one before. So a missing `head_id` breaks a stretch, and so does a headcount with a different number of passengers.

## Output

One column, `passengers`. Return each number once, even if it has more than one such stretch. The rows can come in any order. If no number qualifies, return no rows.
