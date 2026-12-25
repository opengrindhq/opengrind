Soldiers stand in a line, and `rating[i]` is the rating of the soldier at position `i`. All ratings are different.

Pick any three soldiers at positions `i < j < k`. They form a team when their ratings only go up (`rating[i] < rating[j] < rating[k]`) or only go down (`rating[i] > rating[j] > rating[k]`).

<figure data-figure="question"></figure>

Return how many teams can be formed. A soldier can be in many teams. If no three soldiers form a team, return 0.

## Constraints

- There are between 3 and 1000 soldiers.
- Each rating is an integer from 1 to 10^5.
