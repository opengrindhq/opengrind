## Try every k in each round

The best `k` changes every round, because the list does. With `maximumBit = 20` there are about a million `k` to choose from, in up to 100,000 rounds.

XOR, written `^`, compares two numbers bit by bit. A bit of the result is 1 where the two bits differ, and 0 where they match.

The simplest way is to test each `k`. Keep the XOR of the numbers left, and call it the running XOR. In each round, XOR it with every `k` and keep the `k` with the largest score. Then remove the last number.

The picture below does this for the first example. Watch the largest score in each round.

<figure data-figure="every-k"></figure>

It is correct, because every `k` is tested. But at the limits it makes about 100 billion tries. The time is O(n · 2^maximumBit). The space is O(n), all of it for the answers.

## One running XOR, one step a round

The largest score was 7 in every round. That is no accident, and it means we can write down the best `k` without searching.

Look at one bit of `k`. A 1 flips the same bit of the running XOR, and a 0 leaves it. So `k` can make every bit of the score a 1. The picture below does this for the first round.

<figure data-figure="best-k"></figure>

So the best `k` is the running XOR with all its `maximumBit` bits flipped. One XOR does that. The mask is `2^maximumBit - 1`, a number whose `maximumBit` bits are all 1:

`best = current ^ mask`

Now we need the running XOR for each round. Build it once, by XORing in every number of the list.

The rounds need the prefix XORs of the list, longest first. Each round removes one number, and XOR can undo itself. The number's ones flipped some bits when it went in. XOR it in again, and the same bits flip back. The picture below runs the rounds this way. Compare each orange row with the one above it and the blue row.

<figure data-figure="undo"></figure>

### Why it's correct

Every number and every `k` is below `2^maximumBit`, so the score is too. The largest number below that limit is all ones, and our `k` always reaches it. Any other `k` differs in some bit, which leaves a 0 in the score. So the best `k` is also the only one.

Order doesn't matter to XOR. The two copies of a removed number cancel, and the numbers left are untouched. The method never uses the fact that `nums` is sorted.

Two slips break it:

- **Taking the mask from the largest number.** `k` may use bits that no number has. On `[0, 1]` with `maximumBit = 3`, that gives `[0, 1]`, but the answer is `[6, 7]`.
- **Removing from the front.** On `[1, 3, 3, 6]` with `maximumBit = 3`, the first answer is still 0. The second should be 6, but removing the first number gives 1.

The picture below runs the first slip. Red marks the bits its score loses.

<figure data-figure="mask-short"></figure>

### Cost

One pass builds the running XOR, and each round takes two XORs. The time is O(n), whatever `maximumBit` is. The answers take O(n) space, and nothing else grows with the list.
