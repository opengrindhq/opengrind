## Try each minute in turn

Start at zero and ask, for each next minute `t`, whether the batteries can keep all `n` computers running for `t` minutes. Each battery can add at most `t` minutes to the run, so count it as the smaller of its charge and `t`. If those capped amounts add up to at least `n × t`, the minute works. Add one minute at a time until a minute fails, then return the last minute that worked.

This is correct, because a time that works also works for every shorter time. But the answer can be a billion or more, so the loop can run that many times, each with a pass over every battery: O(m × answer) time, O(1) space.

## Search over the running time

Use the same test, but jump straight to the middle of the range instead of counting up. The answer is never more than the total charge divided by `n`, so that is the top of the range. Test the middle candidate. If it passes, the answer is at least that high, so keep the upper half; if it fails, drop the upper half. Each test costs one pass over the batteries, and the range halves each time: O(m log(total / n)) time, O(1) space.

On the second example, `batteries = [10, 4, 4, 3]` and `n = 3`. The top of the range is `21 / 3 = 7`. Testing 6 caps the batteries to `6, 4, 4, 3`, which sums to 17. That is less than `3 × 6 = 18`, so 6 fails. Testing 5 caps them to `5, 4, 4, 3`, which sums to 16, at least `3 × 5 = 15`, so 5 passes. The answer is 5.
