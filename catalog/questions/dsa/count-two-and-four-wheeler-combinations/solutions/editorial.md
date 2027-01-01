## Try every count of four-wheelers

A way is two counts, and both are unknown. But they are tied together: the wheels one kind doesn't use, the other kind must.

So fix one count. Say there are `fours` four-wheelers. They use `4 × fours` wheels, and the rest must all go to two-wheelers. There is at most one number of two-wheelers that does it, so each value of `fours` gives one way or none.

Try `fours` from 0 up to the most that fit. Each time, fill the wheels left with two-wheelers, and count a way if no wheel is spare.

The picture below runs this on 10 wheels. Blue wheels go to four-wheelers and orange ones to two-wheelers. Watch the spare column.

<figure data-figure="every-count"></figure>

No way is missed, because every count of four-wheelers that fits is tried. But `wheels` can be 1,000,000,000, and then the loop makes 250,000,001 passes. That is O(wheels) time and O(1) space.

## Check parity, then count four-wheeler choices

In that run the spare column never changed. That is no accident. Each four-wheeler takes 4 wheels, and taking 4 from an even number leaves an even number. Two-wheelers can always use up an even number.

So for an even total, every count of four-wheelers that fits is a way.

An odd total goes wrong for the same reason. Taking 4 from an odd number leaves an odd number, so one wheel is always spare. The picture below shows it on 7 wheels.

<figure data-figure="odd-total"></figure>

The loop, then, only counts its own passes. We can work that number out instead. If `wheels` is odd, return 0. If it is even, at most `wheels / 4` four-wheelers fit, rounded down. The counts from 0 up to that number all work, so the answer is that number plus one.

<figure data-figure="count-the-counts"></figure>

### Why it's correct

Two different ways can't share a count of four-wheelers, because that count fixes the number of two-wheelers. So counting the four-wheeler counts that work counts every way exactly once.

Three near-misses are common:

- **Skipping the odd check.** For 5 wheels the formula alone gives 2, but the answer is 0.
- **Dividing by 2.** That counts two-wheeler choices, and not all of them work. For 4 wheels it gives 3, but the answer is 2. One two-wheeler leaves 2 wheels, which no four-wheeler can use.
- **Forgetting the plus one.** Using no four-wheelers is a way too. For 8 wheels, leaving it out gives 2 in place of 3.

### Cost

One remainder, one division and one addition, whatever the total. That is O(1) time and O(1) space.
