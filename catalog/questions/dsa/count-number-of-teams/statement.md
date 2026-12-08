There is a line of soldiers, and each soldier has a different rating. Pick any three soldiers at positions `i < j < k`, in line order. The three form a team when their ratings only go up (`rating[i] < rating[j] < rating[k]`) or only go down (`rating[i] > rating[j] > rating[k]`).

Return the number of teams that can be formed. A soldier can be part of many teams.

## Constraints

- There are between 3 and 1000 soldiers.
- Each rating is an integer from 1 to 10^5.
- All ratings are different.
