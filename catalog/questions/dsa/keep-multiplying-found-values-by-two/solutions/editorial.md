## Search the list at each step

Each doubling gives you a new value to look for, and it can sit anywhere in the list.

The direct way follows the rule. Search `nums` for the current value. If it is there, double it and search again. If not, return it. The picture below runs this on the first example, `nums = [8, 1, 4, 16, 2]` with `original = 1`. Watch how much of the list is read again and again.

<figure data-figure="scan-each"></figure>

Each search can read all `n` items. With `k` doublings that is O(n · k) time, and O(1) space. Here `k` is at most ten: a value has to be 1,000 or less to be found, and even 1 passes 1,000 after ten doublings. So this version is fast enough for these limits.

### Why not a single pass?

It is tempting to read the list once and double at every match. But after a doubling, the value you need may be one you have already read. The picture below shows this on the test `chain-in-the-middle`, `nums = [4, 2, 8]` with `original = 2`. Watch the 4.

<figure data-figure="one-pass"></figure>

## One lookup for each value

The search answers one question: "is this value in the list?" It never uses the position it finds. A hash set answers that question in one lookup, on average.

So put every value of `nums` in a set once. Then double while the set holds the current value. The picture below runs it on the third example, `nums = [6, 6, 12, 3]` with `original = 3`. Watch the chain, the row of values you pass through: each one needs a single lookup.

<figure data-figure="set-check"></figure>

### Why it is correct

Nothing here is a choice. From the current value, the only next value is its double. The loop looks up each value of the chain in turn, and it stops at the first one missing. That is the rule in the question, step for step.

- **A gap ends the chain.** In the test `gap-in-chain`, `nums = [16, 1, 8, 2]` with `original = 1`. The chain goes 1, 2, 4. There is no 4, so the answer is 4, and the 8 and 16 never matter.
- **Doubling once is not enough.** With `nums = [1, 2]` and `original = 1`, one doubling gives 2, which is also in the list. The answer is 4. The test `doubled-twice` catches this.
- **The first value may be missing.** Then nothing doubles, and the answer is `original`.
- **The answer can pass 1,000.** In the test `top-value`, 1,000 is in the list and the answer is 2,000.

The loop always ends. Every value is at least 1, so each doubling gives a larger one, and at some point it is larger than everything in the list.

### Cost

Building the set takes O(n) time and O(n) space. After that there is one lookup for each doubling, and one more for the value that is missing. Every doubling uses up a different value of the set, so there are at most `n` of them. The total is O(n) time on average.

What does the set save? On a list of 1,000 items, the searches can read almost 11,000 items. The set reads each item once, then makes at most 11 lookups. The price is the extra memory.
