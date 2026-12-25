You have a row of piles of stones. Pile `i` holds `piles[i]` stones, and sizes can repeat.

One operation chooses a pile and removes half of its stones, rounded down. A pile of 7 loses 3 stones and keeps 4. A pile of 1 loses nothing.

The picture below shows the piles of the first example.

<figure data-figure="question"></figure>

Apply exactly `k` operations, one after another. You may choose the same pile more than once.

Return the smallest total number of stones that can be left in all the piles.

## Constraints

- `1 <= piles.length <= 10^5`
- `1 <= piles[i] <= 10^4`
- `1 <= k <= 10^5`
