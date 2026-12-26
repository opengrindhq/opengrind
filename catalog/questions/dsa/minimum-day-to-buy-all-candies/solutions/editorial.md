## Try every day

There are many ways to spread candies over sales, and we can't try them all. So turn the question around: pick a target day and ask whether everything can be bought by then.

Start with the cost. With `K` candies in all, the normal price for everything is `2K` coins. Each sale candy, a candy bought at the sale price, saves one coin. By day `X` we have had `X` coins, so we need at least `2K - X` sale candies.

How many can we have? A sale candy is paid with one coin, and that coin must have arrived by the sale day. A candy at the normal price can wait until day `X`, so only the sale candies compete for the early coins. The picture below fills the coins of one target day.

<figure data-figure="fill-coins"></figure>

Filling from the last coin back gives the most sale candies. Look at the earliest coin left free. Every candy that could use it, or any later coin, already has one. Every earlier coin is taken. So no other way fits more.

The code doesn't visit each coin. It jumps from one sale day to the one before, and gives out `min(waiting candies, coins between)` at once.

Now try day 1, then day 2, and stop at the first day that works. Watch how many sale candies fit, and how many are needed.

<figure data-figure="each-day"></figure>

One check reads `M` offers and sorts up to `N` kinds. The answer can be `2K`, so this takes O(answer × (M + N log N)) time and O(N) space. With 10 million candies, that is far too slow.

## Search the day with a greedy check

We don't need to check every day on the way up. The picture below compares the two counts for each target day.

<figure data-figure="one-split"></figure>

A later day has one more coin and keeps every earlier sale. So the days that fail come first, then the days that work, and we want the first that works. One check in the middle rules out a whole side.

Keep the answer between `lo` and `hi`. Start them at 1 and `2K`, because on day `2K` everything can be bought at the normal price. Then check `mid`, the day halfway between.

- If `mid` works, every later day works too. Move `hi` onto `mid`, which may be the answer.
- If `mid` fails, every earlier day fails too. Move `lo` to `mid + 1`.

<figure data-figure="halve-days"></figure>

When `lo` and `hi` meet, one day is left. Every day before it fails, and it works, so it is the answer. Halving a range of possible answers like this is called binary search on the answer.

### Traps

Don't count every candy of a kind as a sale candy. The coins of the sale day may be too few, as in `count-all-trap`.

<figure data-figure="early-sale"></figure>

Don't count one candy per offer either. In `one-sale-per-offer-trap`, three candies are all bought in one sale on day 3. Counting one per offer gives day 5.

Skip sales after the target day. In `one-late-offer`, four candies are on sale on day 10, but day 8 already pays the normal price for all. Using that sale early gives day 4.

### Cost

The range has `2K` days and each check halves it, so about 25 checks are enough. That is O(log(answer) × (M + N log N)) time and O(N) space. The Python code sorts the offers once, before the search, so its checks only read them. The sorted list takes O(M) more space.
