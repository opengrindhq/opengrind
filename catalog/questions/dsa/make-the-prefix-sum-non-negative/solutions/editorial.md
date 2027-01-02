## Try every set of moves

When a running total drops below zero, some number has to go to the end. But several numbers could go, and the choice changes every total after it.

One thing is clear. Moving a number that is zero or more never raises a running total. So only negative numbers are worth moving.

The simplest way is to try every set of negative numbers, smallest sets first. Put the set at the end, add up the list, and look for a total below zero. The first set with none uses the fewest moves.

The picture below tries the sets on the fourth example. Watch the red cells, the totals below zero.

<figure data-figure="every-set"></figure>

This is correct, but `n` negative numbers have 2ⁿ sets, and checking one takes `n` steps. That is O(2ⁿ · n) time, and O(n) space for the list in hand. It is far too slow for 100,000 numbers.

## Move the most negative number passed

Add the numbers from left to right and stop at the first total below zero. Call that a dip. Moving a number that comes later doesn't change this total. So one of the numbers already passed has to move, or the one just added.

Every one of them costs one move. The most negative one raises the total the most, so it leaves the most room for later numbers. Take that one.

We need the most negative number again and again. A min-heap gives us that: a pile that always keeps its smallest number in front. Each negative number goes in as we pass it. Always taking the best choice in hand like this is called a greedy approach.

The picture below runs it on the same list. Watch the second dip: the number that moves is not the one just added.

<figure data-figure="lowest-goes"></figure>

### Why it is correct

Take any other plan that got past every earlier dip. It has made at least one move by our first dip, two by our second, and so on. We took the biggest gain each time, so with as many moves its total is no higher than ours. If ours is below zero, that plan needs another move too.

One move always ends a dip. The total was at least zero before the last number was added, and we take out a number at least as negative as that one.

The moved numbers are safe at the end. They are all negative, so the totals there only go down, and they stop at the sum of the whole list. That sum is at least 0.

### The near miss

It is tempting to move the number that caused the dip. That only puts the total back where it was. The picture below does this on the same list.

<figure data-figure="newest-goes"></figure>

It leaves -8 in place, so the total stays low and dips a third time. On `nums = [5, -4, -1, 1, -3, -2, 10]` the same mistake returns 2, but the answer is 1.

### Cost

Each negative number enters the heap once and leaves at most once. A heap step takes O(log n), so the total is O(n log n) time. The heap can hold every number, so it takes O(n) space.

In C++ and Java, keep the running total in a 64-bit integer. Three numbers of a billion already pass the 32-bit limit.
