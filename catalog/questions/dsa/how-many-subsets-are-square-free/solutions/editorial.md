## Grow every subset

A value can be fine on its own and still spoil a product. 2 and 6 are both square-free, but 2 × 6 = 12, and 4 divides 12. So we have to look at what the values do together.

A square divides a product exactly when some prime is in it twice. The prime 2 is in 12 twice, once from the 2 and once from the 6.

The simplest way is to build every subset. Start with nothing picked, add one more value at a time, and check the product. The picture below does this on the first example. Watch what happens to the crossed-out circles.

<figure data-figure="every-subset"></figure>

It is correct, because each subset is reached once, by picking its values from left to right. Stopping at a crossed-out circle is safe too. Multiplying more values in never removes a repeated prime.

But the good subsets alone can be far too many. A list of 1,000 ones has 2¹⁰⁰⁰ − 1 of them. That is O(2ⁿ) time, with O(n) space for the picks.

## Count ways per set of used primes

Suppose we have picked some values and want to add 6. We don't need the product for that. We only need to know whether 2 or 3 was used already.

**So two subsets that use the same primes can share one number.** What may join them next is exactly the same.

Every value is at most 30, so only ten primes matter: 2, 3, 5, 7, 11, 13, 17, 19, 23 and 29. Ten primes make at most 1,024 sets. Keep one number for each set: how many subsets use exactly those primes.

Now take the different values one by one.

- A value with a prime twice, such as 4 or 12, can never be picked. Skip it.
- Any other value can join a set that has none of its primes. The result is a bigger set, so the smaller set's number is added to the bigger one's.
- Copies of one value share all their primes, so at most one copy can be picked. With three copies there are three ways to pick one, so multiply by the number of copies.

The picture below runs this on the fourth example, `[6, 2, 1, 4, 3, 2]`. Watch which sets each value may join.

<figure data-figure="prime-sets"></figure>

### The ones and the empty subset

A 1 has no primes, so it can join any subset and never spoils it. Each 1 doubles the count, with the 1 left out or picked. At the end, take away the empty subset. The picture below finishes the same example.

<figure data-figure="ones-and-empty"></figure>

The order matters. On the test `ones-pair`, two 1s and nothing else, the total is 1, for the empty subset. Doubling twice gives 4, and taking away one gives 3. Taking one away first leaves 0, and doubling 0 stays 0.

### Storing a set as a number

Give each prime one bit, which is 1 once that prime is used. A whole set then fits in one integer, called a bitmask. Two sets share no prime when `used & mask` is 0, and `used | mask` is the set they make together. The code gives a bit only to primes that divide some value, so the fourth example needs just four sets.

This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed or counted twice

A good subset without its 1s holds at most one copy of each different value. Taking the values in order, it skips each one or picks one of its copies. No other subset makes the same choices. Every path keeps its primes apart, so no product has a prime twice.

### Cost

Counting the copies and finding the primes takes O(n) time. Then at most 29 different values each look at up to 1,024 sets, about 30,000 steps however long the list is. That is O(n + 30 · 2¹⁰) time, with O(2¹⁰) space for the sets.
