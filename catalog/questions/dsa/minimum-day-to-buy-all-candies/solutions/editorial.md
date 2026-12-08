## Try every day

Start at day 1 and ask whether every candy can be bought by that day. The first day that passes is the answer.

To check a day `X`, first look at the cost. Every candy costs 2 at the normal price, and each sale candy saves 1 coin. If `s` candies are bought on sale, the total cost is `2K - s`, where `K` is the total number of candies. That must fit in `X` coins.

A sale candy bought on day `d` has to be paid from one of the coins that arrived by day `d`, so each coin can carry at most one sale candy. Filling the coins from day `X` backward, and giving each coin to any kind on sale at or after its day, gives the most sale candies possible. One check takes `O(M + N log N)` time.

Trying every day runs up to `2K` checks, so it takes `O(answer * (M + N log N))` time and `O(N)` space.

## Search the day

If day `X` works, so does every later day, because more coins and more sales only help. So the first working day can be found by halving the range from 1 to `2K`. That takes about `log(answer)` checks, so `O(log(answer) * (M + N log N))` time and `O(N)` space.

## Walkthrough

Take counts `[2, 1]`, with kind 0 on sale on day 2 and kind 1 on sale on day 3. `K` is 3, so buying everything at the normal price costs 6.

Check day 2. Kind 0's sale covers coin slots 1 and 2, so two sale candies fit, saving 2. The cost is 6 - 2 = 4, which is more than the 2 coins held by day 2. It fails.

Check day 3. Kind 1's sale takes slot 3, and kind 0's sale takes slots 2 and 1. That is three sale candies, saving 3. The cost is 6 - 3 = 3, which fits the 3 coins held by day 3. It passes, so the answer is 3.
