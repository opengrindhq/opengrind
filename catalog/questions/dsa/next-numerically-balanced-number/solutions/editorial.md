## Test each number above n

Balanced numbers look random. After 22 comes 122, after 333 comes 1333, and no simple step leads from one to the next. So what can we do without a formula?

Start at `n + 1` and test every number in turn. The first balanced one is the answer. That leaves two questions: how to test one number, and whether the walk ends soon enough.

### Test one number

Keep a tally with ten places, one for each digit from 0 to 9. Read the number's digits and add 1 to the place of each. Then compare each count with its digit.

A digit that doesn't appear is fine. A digit that does appear must have a count equal to its own value. One wrong count is enough to reject the number.

The picture below starts from 1328. Each row is the tally of one number. Watch for the first count that is above zero and differs from its heading.

<figure data-figure="walk"></figure>

Each number starts a fresh tally. Counts left over from the number before would spoil the next test.

### Why it's correct

The test is the definition itself. The walk goes up by 1 and stops at the first number that passes. Every smaller number above `n` has already failed, so none was skipped.

It starts at `n + 1`, because the answer must be strictly greater. From 22 the answer is 122, not 22.

The easy mistake is to leave the digit 0 out of the check. A 0 would have to appear zero times, so no balanced number contains one. The picture below runs that mistake from 1020.

<figure data-figure="zero-skipped"></figure>

### How far the walk can go

A balanced number has one 1, two 2s, three 3s and so on. So its length is the sum of the different digits it uses.

With six digits, the largest is 666666. With seven digits, the choices are 7; 1 and 6; 2 and 5; 3 and 4; or 1, 2 and 4. The smallest number any of them makes is 1224444. Nothing balanced lies between the two.

<figure data-figure="gap"></figure>

That is the widest stretch for any `n` up to 1,000,000. The limit is what makes this simple walk good enough.

The answer can be larger than the limit on `n`. A list of balanced numbers that ends at 1,000,000 has nothing to return for `n = 666666`.

### Cost

Let `a` be the answer. We test `a - n` numbers, at most 557,778 of them. Each has at most seven digits, and its tally has ten places. So the time is O(a - n), about ten million small steps at worst.

The tally always has ten places, so the space is O(1).
