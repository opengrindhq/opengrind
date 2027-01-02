You get a list `start` of `n` integers and an integer `d`. Range `i` holds every integer from `start[i]` to `start[i] + d`, both included. The ranges come in any order, and they may overlap or be the same.

Pick one integer from each range. The score of your picks is the smallest absolute difference between any two of them. Two ranges may pick the same integer, and then the score is 0.

<figure data-figure="question"></figure>

Return the largest score you can get.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `start`
- `0 <= start[i] <= 10^9`
- `0 <= d <= 10^9`
