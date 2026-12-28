## Search the level, testing each guess

Every pour loses water. So the final level depends on how much we pour, and how much we pour depends on the final level.

With no loss, the level would be the average. So guess the average first, and see what goes wrong.

A bucket above the level can give its extra water. A bucket below it needs the difference. Only part of what is given arrives. The picture below adds this up for the fourth example, where `loss` is 25. Watch what each bucket gives or needs.

<figure data-figure="test-average"></figure>

The high buckets give 13, but only 9.75 arrives, and 13 is needed. The average is too high.

It is tempting to take the lost 3.25 off all six buckets evenly. That gives about 5.46, but the answer is about 5.41. At a lower level the high buckets pour more, so more leaks.

### Test a level instead of working it out

We can't write down the level straight away, but we can test any guess. Add up what the high buckets give, take off the loss, and compare it with what the low buckets need.

If enough arrives, every bucket can hold at least that level. If too little arrives, the level is out of reach.

Now raise the guess. The low buckets need more, and the high ones have less to give. So once a level fails, every higher level fails too. Once a level works, every lower level works. The answer is where the two sides meet.

Keep a range for the answer. `lo` starts at 0 and `hi` at the fullest bucket. Test `mid`, the level halfway between.

- If enough arrives, the answer is `mid` or higher. Move `lo` up to `mid`.
- If not, the answer is lower. Move `hi` down to `mid`.

The picture below runs the first six rounds. Watch the green and grey close in on each other. `lo` and `hi` in the table are their edges, and the answer stays between them.

<figure data-figure="close-in"></figure>

Halving a range of possible answers is called binary search on the answer.

### Make each test fast

Visiting every bucket in every round repeats the same additions. Sort the buckets once, and the low ones are all on the left.

Then store, for each place, the total water in the buckets before it. These totals are called prefix sums. With them, each side of the test takes one subtraction and one multiplication.

The picture below runs the same six rounds. The blue totals are the ones each round reads. The loss comes off last, before the two sides are compared.

<figure data-figure="two-sums"></figure>

To find how many buckets are below `mid`, search the sorted list. That is a small binary search inside each round.

### When to stop

The level can be a fraction, so `lo` and `hi` may never meet. Stop when the gap is too small to matter. It starts at most 10,000 wide, and 30 halvings bring it under 0.00001. The code always runs 100 rounds, which is more than enough.

### Why it is correct

`lo` always holds a level that works, and nothing above `hi` ever does. So the answer stays between them in every round. Pouring straight from a high bucket to a low one is always best, because water that goes through a third bucket leaks twice.

### A trap

The share that arrives is `(100 - loss) / 100`, not `loss / 100`. With a loss of 50 the two are the same, so the first example passes either way. The fourth example, with a loss of 25, catches the mistake.

### Cost

Sorting takes O(n log n) time. Each of the 100 rounds then takes O(log n), so sorting is the larger part. The sorted copy and the totals take O(n) space.
