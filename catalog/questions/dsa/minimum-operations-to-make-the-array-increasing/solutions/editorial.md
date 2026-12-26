## One pass, left to right

Raising one element can break the next pair. In `[2, 2, 2]`, raising the second 2 to 3 leaves the third one behind. So how do we fix a pair without redoing the work?

### Adding 1 at a time

Start with the simplest plan. Go left to right, and while an element is not bigger than the one before it, add 1 to it and check again.

This gives the right answer, but it performs every operation. The first element can be 10,000 with 4,999 ones after it, and each of those has to climb past 10,000. That is more than 62 million additions for an array of 5,000 elements.

### The lowest value it can end on

We don't need to climb. When we reach an element, the one before it is settled, and we know the value it ended on. There are two cases:

- **The element is already bigger.** Leave it alone.
- **It is equal or smaller.** It has to reach one more than the value before it. A subtraction gives the number of operations.

So the only thing to remember is `prev`, the value the last element ended on. The picture below runs this on `nums = [4, 2, 6, 6]`. Count the orange squares: each one is an operation.

<figure data-figure="walk"></figure>

### Why no plan does better

The first element can't end below its own value, because an operation only adds. The second can't end below its own value either, and it has to beat the first. That gives it a lowest possible value too, and so on along the array.

The pass puts every element exactly on its lowest value. Any other plan ends each element at least as high, so it uses at least as many operations.

Could an extra operation early on pay off later? The next picture tries it, with element 1 going one higher than it must.

<figure data-figure="one-higher"></figure>

The extra height only gives the next element more to beat. This is why taking the cheapest choice at each element, a greedy method, is safe here.

### Two traps

The element before may have been raised. Compare with the value it ended on, not the value it was given. The picture below makes this mistake on `nums = [2, 2, 2, 2]`.

<figure data-figure="given-value"></figure>

The other trap is equal neighbours. Strictly increasing means they are not allowed, so the check is `nums[i] <= prev`, not `<`. On `nums = [5, 5]`, using `<` returns 0, but the answer is 1.

An array with one element needs no special case. The loop never runs, and the total stays 0.

### Cost

Each element takes one comparison and at most a few additions. So the time is O(n), however far apart the values are. We keep a few numbers and nothing else, so the space is O(1).
