## Try every order

The numbers never change, only their order. But the order decides every prefix count, and it isn't obvious which one is best.

The simplest way is to try them all. For each order, walk from the start and keep a set of the values seen. The size of the set is the prefix count. Add up the counts and keep the smallest total.

The picture below does this for `nums = [-3, -3, 8]`. Watch where 8 lands.

<figure data-figure="every-order"></figure>

The answer is right, but the work explodes. Ten different numbers already have over 3 million orders. That is O(n × n!) time and O(n) space, so 100,000 numbers are out of reach.

The picture does show something useful. When 8 came later, it raised fewer counts.

## Largest groups first

Adding the counts position by position hides what each value costs. So give each value its own row, and shade it from its first copy to the end. The picture below does this for the first example, in the order given.

<figure data-figure="count-by-value"></figure>

The total is the number of shaded cells. A value costs one for its first position and one for every position after it. Its later copies cost nothing more.

So we want every new value to start as late as possible. What can hold it back? Only more copies of values that have already started. So use up all the copies of one value before starting the next.

That leaves the order of the groups. Placing the small ones first may seem tidy, since the big group then costs little. The picture below tries it on the same numbers.

<figure data-figure="smallest-first"></figure>

The small groups run out at once, so new values pile up at the start. The total is 21, worse than the 18 we began with.

So do the opposite. Count the copies of each value, sort the counts from largest to smallest, and place the groups in that order. A group placed after `placed` other numbers adds `n - placed` to the total. Making the best choice at each step like this is called a greedy algorithm.

<figure data-figure="largest-first"></figure>

Now the rows start late. The green cells, which cost nothing, are as many as they can be, and the total is 14.

### Why no order does better

Take any order, and look at the moment its third value starts. Every position before it holds one of two values. Two values can't fill more positions than the two largest groups do.

So the third value can't start later than it does in our order. The same holds for the second value, the fourth and all the rest. Every row is as short as it can be, all at the same time.

Groups of equal size can go in either order, because each fills the same number of positions.

One detail is easy to miss. With 100,000 different numbers the total is 5,000,050,000. That is too big for a 32-bit integer, so keep the total in a 64-bit one.

### Cost

Counting the copies takes one pass. There are at most `n` counts, so sorting them takes O(n log n) time, and the walk over them is shorter. The counts take O(n) space.
