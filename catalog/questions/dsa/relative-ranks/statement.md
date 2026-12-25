Some athletes have finished a competition, and no two have the same score. The highest score takes first place, the next highest takes second place, and so on.

Each place has a label:

- First place is `"Gold Medal"`.
- Second place is `"Silver Medal"`.
- Third place is `"Bronze Medal"`.
- Every later place is its number written as text, so fourth place is `"4"`.

You are given the array `score`, where `score[i]` is the score of athlete `i`. Return an array where entry `i` is the label of athlete `i`.

<figure data-figure="question"></figure>

With fewer than three athletes, only the first labels are used.

## Constraints

- `1 <= score.length <= 10^4`
- `0 <= score[i] <= 10^6`
- All values in `score` are different.
