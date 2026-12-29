## Cheapest cover ending at each position

A part that is cheap now can leave letters that only an expensive part can cover. So we can't pick parts one at a time by price.

We could try every set of placements. But each place where a part matches is either used or not, so the number of sets doubles with every match. A target of 2,000 letters has far too many.

Look at the last part instead. Some placed part ends exactly at the last letter. The parts before it are the same question on fewer letters, so work out the shorter answers first and keep them.

Let `best[i]` be the least cost to cover the first `i` letters, using parts that fit inside them. `best[0]` is 0, because no letters need no parts. For each `end`, try every part that matches and ends there. It begins right after the first `start` letters. What may come before it?

The tempting answer is a cover of exactly `start` letters, so the parts are glued end to end. The picture below runs that rule on `abcd`, with `ab` and `bcd` at 1 each. Watch the last step.

<figure data-figure="glue"></figure>

Gluing asks box 1, which has no cover, and gives up. But `ab` and `bcd` can share the `b`, for a total of 2.

So the part can lean back over letters that are already covered. The cover before it only has to leave no gap. It may stop at `start`, or anywhere after that and before `end`. We take the cheapest:

`total = min(best[start], ..., best[end - 1]) + cost`

The picture below runs this on `bread`. The brace marks the boxes a part may follow, and the orange one is the cheapest. Watch `rea`: box 1 is ∞, so it follows box 2 and lies over the `r` again.

<figure data-figure="boxes"></figure>

The answer is 6: `br`, `rea` and `ad`, for 2 + 3 + 1. Gluing would have paid 7, for `br` and `ead`.

Building each answer from smaller answers already kept is called dynamic programming.

### Why nothing is missed

Take the cheapest cover of the first `end` letters and list its parts by where they end. If two end at the same place, the longer one covers everything the shorter one does, so we can drop the shorter. Now the last part ends at `end`, and the loop tries it. The parts before it end earlier and leave no gap, so they are a cover of `start` letters or more. Its cost can't be less than that box.

A box with no cover must stay at ∞, not 0. With only `aa` on `aaab`, nothing covers the `b`. If ∞ were 0, the code would return 0, but the answer is -1.

### Cost

Let `n` be the target's length, `m` the number of parts and `L` the longest part's length. For each of the `n` positions we try `m` parts. Each try compares up to `L` letters, then looks at up to `L` boxes. That is O(n * m * L) time: at most 2,000 × 50 × 20 = 2 million letters compared, and as many boxes read. The boxes take O(n) space.
