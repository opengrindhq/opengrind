Design a class `TweetCounts` that keeps track of when each tweet name was posted, and answers how many of the posts recorded so far fall into each chunk of a period.

A period runs from `start_time` to `end_time`, both included, in whole seconds. It is cut into chunks that begin at `start_time`. The chunk length depends on the frequency: `"minute"` is 60 seconds, `"hour"` is 3600 seconds and `"day"` is 86400 seconds. A chunk covers its full length, except the last one, which stops at `end_time` even when it is shorter. A minute chunk that starts at 0 covers the times 0 to 59.

Implement the class `TweetCounts`:

- `TweetCounts()` creates an object with no posts.
- `record_tweet(tweet_name, time)` stores one post of `tweet_name` at `time`, in seconds. The same name can be posted at the same time more than once.
- `get_tweet_counts_per_frequency(freq, tweet_name, start_time, end_time)` returns one number per chunk, in order: how many of the posts of `tweet_name` recorded so far have a time inside that chunk. `freq` is `"minute"`, `"hour"` or `"day"`.

Names are case-sensitive. A name that was never recorded has no posts in any chunk.

## Constraints

- `0 <= time`, `start_time` and `end_time` are at most `10^9`
- `0 <= end_time - start_time <= 10^4`
- At most `10^4` calls in total to `record_tweet` and `get_tweet_counts_per_frequency`
