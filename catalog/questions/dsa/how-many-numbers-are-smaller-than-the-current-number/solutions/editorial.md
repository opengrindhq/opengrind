## Compare every pair

One answer is easy: compare the number with the whole list and count the smaller ones. The list needs an answer at every position, though, and the slow way starts again for each one.

So take each number `x` in turn. Go through the whole list and add one for every number below `x`. Comparing `x` with itself does no harm, because a number is never smaller than itself.

The picture below runs this on the first example, `[5, 3, 5, 0]`. Watch the third step.

<figure data-figure="every-pair"></figure>

Every number is checked against every other, so the counts are right. The slip to avoid is `<=` in place of `<`. On `[7, 7, 7, 7, 7]` it gives 5 everywhere, and the answer is 0.

There are `n` passes of `n` comparisons, which is O(n²) time. For 500 numbers that is 250,000 comparisons, so it passes here. The answers take O(n) space.

The waste is easy to see. Both 5s ran the same pass and got the same answer.

## Count each value, then add up the smaller counts

Equal numbers always share one answer. So we need one answer per value, and there are only 101 values, from 0 to 100.

Give each value a counter, in order. One pass over the list fills them.

<figure data-figure="tally"></figure>

Now look at any slot. **The counters to its left hold exactly the numbers smaller than it.** Adding them up gives its answer.

We don't add them again for every slot. Walk the values from 0 up and keep a running total. At each value, write the total down first, then add the value's own counter. A running total like this is called a prefix sum.

The picture below shows the walk. At each stop, the tinted counters are the ones already in the total when we reach `v`.

<figure data-figure="add-up"></figure>

A value whose counter is 0 isn't in the list. Nobody will ask for its answer and it adds nothing, so the walk skips it.

Each number's answer is now waiting in its value's slot. Go through the list once more and copy the answers out. The 5 still repeats, but each time is a single look.

<figure data-figure="read-off"></figure>

### Why it is correct

When the walk reaches `v`, the total holds the counters of every value below `v` and no others. Each number raised one counter by one, so the total is how many numbers are smaller than `v`. Copies are all counted, and numbers equal to `v` are not in the total yet.

Three slips break it:

- **Adding the counter before writing the total.** Equal numbers are then counted too. On `[7, 7, 7, 7, 7]` it returns 5 everywhere, not 0.
- **Counting different values, not numbers.** On `[3, 1, 1, 3]` each 3 has two smaller numbers. Counting the value 1 once gives 1.
- **Making 100 slots.** The value 100 then has no slot, so `[0, 100]` fails. The values 0 to 100 need 101.

### Cost

Filling the counters takes `n` steps, the walk takes 101, and copying the answers takes `n`. That is O(n) time.

The answers take O(n) space. The two rows of 101 slots stay the same size for any list.

This works because the range is small. If values could reach a billion, sort a copy of the list instead. The first position of a value in the sorted copy is how many numbers are smaller than it.
