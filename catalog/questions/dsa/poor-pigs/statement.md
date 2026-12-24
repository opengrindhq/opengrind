You have `buckets` buckets of liquid. Exactly one holds poison, and the rest hold water. They all look the same, so you use test pigs to find the poisoned one.

You test in rounds:

- At the start of a round, you choose which living pigs drink from which buckets. A pig may drink from any number of buckets, and many pigs may drink from the same bucket. Drinking takes no time.
- You then wait `minutes_to_die` minutes. Every pig that drank from the poisoned bucket in this round dies, and every other pig stays healthy.
- After the wait, you see which pigs died. Only then can the next round start.

You have `minutes_to_test` minutes in all. A round counts only if its full wait fits in that time.

Return the smallest number of pigs that always lets you find the poisoned bucket in time, whichever bucket it is.

If there is only one bucket, it must be the poisoned one, so the answer is `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= buckets <= 1000`
- `1 <= minutes_to_die <= minutes_to_test <= 100`
