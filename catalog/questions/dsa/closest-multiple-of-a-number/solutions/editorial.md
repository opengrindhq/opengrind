## Step outward from n

The multiples of `m` go on forever in both directions. We need the one nearest to `n`, without searching them all.

The simplest way is to start at `n` and work outward. Test `n` itself, then the integers 1 away, then 2 away, and so on. A number is a multiple of `m` when dividing it by `m` leaves nothing over.

Because we go in order of distance, the first multiple we meet is a closest one. Two numbers sit at each distance, one below `n` and one above. Testing the lower one first settles a tie, since a tie goes to the smaller multiple.

The picture below runs this on the first example, `n = 10` and `m = 4`.

<figure data-figure="outward"></figure>

The code is correct, but it can be slow. Multiples are `m` apart, so the closest one can be up to `m / 2` away. With `m` at a billion, that is half a billion steps. So the time is O(m), and the space is O(1).

Most of those steps test numbers that were never going to be multiples. We can work out where the multiples are instead.

## Compare the two neighbours

Mark the multiples of `m` on a number line, and `n` falls among them. Only two can be closest: the last one at or below `n`, and the next one up. Every other multiple is farther away than one of these.

Division finds the lower one. Divide `n` by `m`, round down, and multiply back by `m`. Call the result `lo`. The next multiple up is `hi = lo + m`.

The picture below runs this on the second example, `n = 20` and `m = 7`. Watch the two distances at the last step.

<figure data-figure="two-sides"></figure>

When the two distances are equal, the smaller multiple wins. So the code returns `lo` when its distance is less than or equal to the other one. The first example is such a tie.

<figure data-figure="tie"></figure>

When `n` is itself a multiple, `lo` equals `n` and its distance is 0. The code returns `n`, as it should.

### When n is negative

Rounding down means moving left on the number line, for a negative number too. So `lo` is still at or below `n`. The third example shows it.

<figure data-figure="below-zero"></figure>

Rounding down is called floor division. In Python, `//` does it. In C++ and Java, `/` rounds toward zero instead, which moves a negative number up. JavaScript's `Math.trunc` does the same. The picture below runs that mistake on `n = -5` and `m = 3`.

<figure data-figure="toward-zero"></figure>

It returns -3, which is 2 away. The answer is -6, only 1 away. That's why the C++ and Java code takes 1 off the quotient when the remainder is negative.

### Cost

There is one division and a few additions, whatever the size of `n` and `m`. So the time is O(1) and the space is O(1).

In C++ and Java, the code keeps these values in 64-bit integers. They would fit in 32 bits with these limits, but larger ones could overflow.
