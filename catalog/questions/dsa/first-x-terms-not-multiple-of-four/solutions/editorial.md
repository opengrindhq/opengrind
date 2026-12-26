## Test each value in order

We know how many values to return, but not how many we must look at to find them.

The simplest way is to follow the question. Start at `N = 0` and work out the value `3 * N + 2`. Divide it by 4 and look at the remainder. If the remainder is 0, the value is a multiple of 4, so drop it. Otherwise add it to the list. Then move on to the next `N`, and stop when the list holds `x` values.

The picture below does this for `x = 6`. Watch the list: a dropped value uses up an `N`, but fills no place.

<figure data-figure="scan"></figure>

This is correct because the values only grow, and we test every one of them in order. So nothing that belongs in the list is passed over. The first `x` values we keep are the first `x` there are.

### When to stop

The usual mistake is to loop over `N` from 0 to `x - 1`. That tests `x` values, but some of them are dropped. The picture below shows it for `x = 3`.

<figure data-figure="fall-short"></figure>

So the loop must go by the length of the list.

A fixed limit on `N` fails too. Say we stop after `N = 99,999`, because `x` is never above 100,000. Those 100,000 values leave only 75,000 to keep, so `x = 100,000` comes back 25,000 short.

### How many values get dropped

The loop always ends, because the dropped values follow a fixed pattern.

<figure data-figure="one-in-four"></figure>

Any four values in a row hold exactly one multiple of 4. So two dropped values are never next to each other.

The test must be on the value, not on `N`. For `N = 0` the value is 2, which we keep, though 0 is a multiple of 4. For `N = 2` the value is 8, which we drop.

### Cost

Three of every four values are kept, so the loop tests about `4x / 3` values. Each takes the same small amount of work, so the time is O(x). For the largest `x`, that is about 133,000 steps.

The list holds `x` values, so the space is O(x). Beyond the list, we keep only a few variables.

No method can beat O(x) here, since writing out `x` values already takes that long. The pattern could let us jump straight over each dropped value. That saves a quarter of the steps at most, and the plain test is easier to get right.
