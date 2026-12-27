## Refill when a request arrives

The bucket changes all the time, even when nobody is asking. A request has to know how full it is at one exact moment.

The direct way is to run a clock. At every millisecond, add a little to the bucket, then check whether a request has come. That gives the right answers. But times go up to a billion, so two requests far apart would still cost a billion updates.

Look at what those updates do. The picture below shows one long wait. It has a bucket of its own, not one of the examples: 2 tokens, with 1 back each second. It starts the wait empty. Before you step on, guess what the next request will find.

<figure data-figure="one-gap"></figure>

Between two requests nobody takes a token. So the level can only rise at a steady pace, or rest at full. **The old level and the length of the wait give the new level in one sum:** add what the wait earned, and trim it to the capacity.

### Counting in thousandths

A request at 8 ms may find only 0.6 of a token, so we need parts of tokens. Decimals are risky here: ten additions of 0.1 come to slightly less than 1, and a request that should pass is denied.

So count in thousandths of a token. At 200 tokens a second, each millisecond brings back exactly 200 thousandths. Every value is an integer, and a whole token is 1000.

### One update for each request

Keep two values: the tokens in the bucket and the time of the last update. When a request comes, first bring the bucket up to date. Then take a token if a whole one is there.

The picture below runs this on the fourth example. Watch the request at 8 ms. It is denied, but the part of a token it found stays and helps the request at 10 ms.

<figure data-figure="one-update"></figure>

Updating a value only when somebody needs it is called a lazy refill.

### Why the answers are right

After each update, the count is exactly what a clock would have reached. The rise is steady, so adding the wait in one go equals adding it millisecond by millisecond. Trimming once at the end is safe too. Nothing leaves the bucket during the wait, so once it is full it stays full.

A denied request changes the time as well as the count. Its refill is already in the bucket. If the old time stayed, the next request would earn the same wait twice. On `rate-limited-stream`, that mistake allows the request at 1600 ms, which should be denied.

The trim matters most after a quiet spell. The picture below runs the same code without it, on two bursts ten seconds apart.

<figure data-figure="no-brim"></figure>

### Cost

Each request does a fixed amount of work, however long the wait before it. That is O(n) time for `n` requests. The bucket needs two numbers, so the extra space is O(1), plus the list of answers.

One wait can earn 10⁹ × 1000 thousandths. That doesn't fit in 32 bits, so the C++ and Java code counts tokens in 64-bit integers.
