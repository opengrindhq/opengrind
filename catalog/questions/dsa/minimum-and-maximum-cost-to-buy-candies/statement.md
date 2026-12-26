A shop sells candies, and `costs[i]` is the cost of candy `i`. Two candies may cost the same. You want all of them, and you get them in a series of purchases.

In each purchase, you pay for one of the candies still left. Then you take other candies for free:

- If at least `k` others are left, you take exactly `k` of them.
- If fewer than `k` others are left, you take all of them.

You choose which candy to pay for, and which ones to take free. You keep making purchases until no candy is left.

Find the least total you can pay for all the candies, and the most total you can pay. Return them as `[minimum, maximum]`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^9`
- `0 <= k <= 10^5`
