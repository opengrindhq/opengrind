## Keep the total at zero as you build

There are endless lists of `n` different integers. Most of them don't add up to 0.

The direct way is to try choices of `n` different numbers from a range, and add up each one. Even for `n = 6`, there are 1,716 ways to choose six numbers from -6 to 6. For `n = 20`, choosing from -20 to 20, there are about 269 billion. The time grows exponentially with `n`, so 1000 is out of reach.

But any valid list will do. So we don't have to search: we can build one that is right by design.

A number and its opposite, like 4 and -4, add up to 0. Add both, and the total is back where it was. So for each `k` from 1 up to half of `n`, rounded down, add `k` and `-k`.

The picture below runs this on the first example. Watch the number line: each step turns two white numbers green.

<figure data-figure="walk"></figure>

### When n is odd

Pairs always fill an even number of places. With 7 places, three pairs fill 6 and one place stays empty. Code that stops there returns 6 values, and the test `seven-values` catches it.

What can go in that place? The total is already 0, so the last value must add nothing. Only 0 does that. No pair contains 0, because `k` starts at 1, so 0 is still unused.

The picture below runs the full method on `n = 9`. The last step adds its pair and then 0.

<figure data-figure="odd"></figure>

When `n = 1`, there are no pairs at all, and the list is just `[0]`.

### Why it is correct

- **The count is right.** The pairs fill `n` places when `n` is even and `n - 1` when it is odd. In the odd case, 0 fills the last one.
- **The total is 0.** Each pair adds 0, and so does the 0.
- **Every value is different.** Each `k` is used in one pair only. One number of the pair is above 0 and the other is below it, so they never meet.

### The tempting mistake

It is easy to fill the last place with any number at hand. The version below uses a copy of 1.

<figure data-figure="copy"></figure>

Two rules break at once: 1 appears twice, and the total is 1. The test `three-values` catches it with `[1, -1, 1]`, and so does the third example, drawn here. An even `n` never needs a last value, so always test an odd one.

### Cost

Each step of the loop adds two values, so the time is O(n). The list we return holds `n` values, which is O(n) space. Nothing else grows with `n`. We can't do better, because any answer has `n` values to write.
