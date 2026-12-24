## Try every subsequence

There are two choices to make at once: which digits to pick from each list, and how to mix them. A digit that looks good in its own list may block a better one in the other.

The simplest way is to try everything. Take some digits from `nums1` and the rest from `nums2`, each in order. Weave the two picks into the largest number they can make, and keep the best number seen. How to weave well comes later on this page.

The picture below runs this on the third example. Watch the second step.

<figure data-figure="every-pick"></figure>

The second step takes the same counts as the first, but picks the 1 where it could have had the 6. That can never win. Most steps are wasted like this.

No pick is skipped, so the answer is correct. But the number of ways to pick `k` digits out of `m + n` is C(m+n, k). For two lists of 500 digits and `k = 500`, that number has 300 digits. Each weave costs up to k² more, so the time is O(C(m+n, k) × k²). The space is O(m+n).

## Try every split, then merge greedily

Fix how many digits each list gives, and only one pick per list matters: its largest one. All picks of that count are equally long. Swap in a larger one, keep the same mixing, and the number gets larger too.

That leaves three smaller jobs: find the best pick of one list, weave two picks, and try each split.

### The best pick of one list

Say we take 2 digits out of 4. Then 2 digits can be dropped. Read the list once and keep the digits in a row. When a bigger digit comes, take smaller ones off the end while there are digits to spare. A bigger digit further forward always makes a larger number.

The picture below does this on the fourth example, first to take 2 digits from `nums1`, then 3. Watch what the 9 can take off each time.

<figure data-figure="one-list"></figure>

We only add and take off at the end, so the row is a stack. This technique is called a monotonic stack: while there are digits to spare, the kept digits never go up.

If digits are still to spare at the end, cut the row to its count. An equal digit stays, because dropping it gains nothing and wastes a drop.

### Weaving two picks

Now both picks are fixed and every digit gets used. The bigger next digit should go first. But what if the next digits are equal? The picture below always takes from `nums1` then.

<figure data-figure="next-digit-only"></figure>

The tie hid the 9 behind the second 6. So compare all that is left of both picks, not only the next digit, and take from the larger side.

<figure data-figure="whole-rest"></figure>

If one side runs out while they are still equal, the longer side counts as larger. Taking from it reaches its extra digits sooner, and nothing is lost if they are small.

### Every split

We can't tell the right split in advance, so we try them all. The picture below does this on the first example.

<figure data-figure="every-split"></figure>

`nums2` starts with the bigger digit, so taking as much as possible from it looks tempting. Yet the best split takes only its 9. The number also goes up, down and up again, so we can't stop early.

The first list can give at most `min(m, k)` digits, and at least `k - n` (or 0, if that is negative), because the second list has only `n`.

### Why it is correct

The best number takes some count from each list, so it belongs to one of the splits. For that split we use the best pick of each list and the best weave of the two. No other number with those counts is larger, and we compare all the splits.

### Cost

There are at most `k + 1` splits. Finding both picks reads each list once, because a digit is added once and taken off at most once. That is O(m + n) per split.

A weave places `k` digits, and each comparison may look at up to `k` digits, so it costs O(k²). In total the time is O(k × (m + n) + k³). Most comparisons end at the first digit, so real runs are much faster. The picks and the numbers hold at most `m + n` digits, so the space is O(m + n).
