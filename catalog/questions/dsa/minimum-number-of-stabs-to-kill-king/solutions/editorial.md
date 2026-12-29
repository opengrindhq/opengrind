At each health there may be several stabs to choose from. The one that drops the health most isn't always the best, so we need a way to compare them without guessing.

## Try every stab

Suppose we knew the fewest stabs for every health one stab away. We would go to the one with the smallest count, and add 1 for that stab.

So ask the same question again at each health a stab reaches. This stops at 0, which needs no stabs.

To find the larger factors of `n`, try each `d` from 2 while `d * d <= n`. When `d` divides `n`, it is the smaller factor, and the stab lands on `n / d`.

The picture below runs this on 6. Watch the small healths near the bottom.

<figure data-figure="every-stab"></figure>

This is correct, because every allowed stab is tried at every health. But health 1 is solved three times just to answer 6, and the repeats pile up. For `n = 100` the function is called 59,490 times.

### Cost

Doubling `n` multiplies the calls by about `n` at most. It takes `log n` doublings to get up to `n`, so the time is at most O(n^log n). That grows faster than any fixed power of `n`. The calls waiting to finish go `n` deep, so the space is O(n).

## Best answer for each smaller health

The fewest stabs from health 2 never change, however we got there. So solve each health once and write its count down.

**Every stab lands on a lower health.** So if we go up from 1, every count we need is already written.

Keep a table with one box for each health. Box 0 says 0. For each health after it, look at the box each stab reaches, take the smallest count, and add 1.

The picture below fills the boxes up to 12. Watch the last step, where three stabs disagree.

<figure data-figure="boxes"></figure>

Filling a table of small answers in order, so bigger ones can read them, is called bottom-up dynamic programming.

### Why it is correct

The first stab from a health must be one of the allowed ones. After it, the best we can do is the count in the box it reaches. We compare all of those boxes, so no shorter way is missed. They belong to lower healths, so their counts are final.

### Why not stop at the first factor?

A quicker rule: divide by the first `d` that works, and take 1 away only when none does. The picture below follows it from 30, the test `trap-30`.

<figure data-figure="first-factor"></figure>

The rule sees 15 and stops looking. Going to 6 finishes sooner.

### Why not drop as low as possible?

That suggests the opposite rule: take the largest `d`, which leaves the least health. It gives the right answer for every health up to 32. The picture below follows it from 33, the test `trap-33`.

<figure data-figure="lowest-landing"></figure>

Health 32 is nearly three times 11, yet it needs fewer stabs. So taking 1 away has to be compared too, even when there is a factor pair.

### Two more slips

Use `d * d <= h`, not `d * d < h`. The two factors may be equal, and without that case 4 can't drop to 2. The test `four` then gets 4 instead of 3.

Land on the larger factor, not on `d`. From 8 the health becomes 4, not 2. The test `eight` catches the mix-up.

### Cost

There are `n` boxes. Filling box `h` tries every `d` up to `√h`, so the time is O(n √n). For `n = 1000` that is about 20,000 tries. The table holds one count for each health, so it takes O(n) space.
