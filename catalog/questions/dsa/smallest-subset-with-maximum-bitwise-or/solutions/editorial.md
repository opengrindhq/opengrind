## Try the smallest groups first

The answer needs two things at once: the largest OR, and the fewest numbers that reach it.

The first one is easy. Taking one more number never removes a bit from an OR. So the largest OR is the OR of all the numbers. Call it the target.

The hard part is the fewest numbers. The simplest way is to try groups by size: the empty group, then every single number, then every pair, and so on. Stop at the first group whose OR is the target.

The picture below does this for `[1, 2, 4, 6]`. The target is 7. Watch where it stops.

<figure data-figure="groups"></figure>

This is correct, because every smaller group was tried first. It also handles a list of zeros: the empty group already has OR 0, so the answer is 0.

Now the cost. In a smallest group, each number brings a bit that no other number in it has. Every value is below 1,024, which is 10 bits, so the answer `k` is at most 10. But with 10,000 numbers and an answer of 10, we would try more than 10³⁰ groups first. The time is O(k · nᵏ). The space is O(k), for the group being tried.

## Fewest elements per OR value

There are far too many groups, but very few different ORs. With 10 bits there are at most 1,024.

Take two groups with the same OR, such as `[2, 4]` and `[6]`. Whatever number we add next, their new ORs are equal too. So the larger group can never win, and we can forget it. **For each OR, we only need the fewest numbers that make it.**

So keep one box for each OR. Box 0 starts at 0, because taking nothing makes OR 0. Every other box starts at ∞, which means that no group makes that OR yet.

Then add the numbers one at a time. Every group so far can leave the new number `v` out, and its box stays as it is. Or it can take `v`: box `mask` offers its count plus 1 to box `mask | v`. Each box keeps the smaller count.

The picture below does this for the same list. Watch box 7. It is first reached with 3 numbers, and the last step brings it down to 2.

<figure data-figure="boxes"></figure>

This is dynamic programming over sets of bits, often called bitmask DP. Each index into the list `best` is a set of bits written as a number.

### Why it's correct

Every subset is built by leaving out or taking each number in turn, so none is missed. The only groups we drop have the same OR as a group that is no larger. The answer is the box of the target.

Repeated values can be skipped, because a second copy adds no bit. Zeros can be skipped for the same reason.

### The tempting shortcut

It is tempting to go down the list once and keep each number that brings a new bit. The picture below runs that idea on the test `greedy-trap`.

<figure data-figure="greedy"></figure>

It returns 3, but the answer is 2. A number that helps now can be a wasted pick later. The boxes avoid this, because they keep a count for every OR and don't commit to one group.

### Details in the code

The number of boxes comes from the values, not from the length of the list. The list `[7]` has one number but needs boxes 0 to 7.

C++ and Java have no integer ∞. There the code uses `arr.length + 1`, which is more than any real count.

### Cost

Call `d` the number of different values and `B` the number of bits. Finding the target reads all `n` numbers once. Then each different value visits all 2ᴮ boxes. That is O(n + d · 2ᴮ) time, about a million updates at the limits. The space is O(d + 2ᴮ), for the different values and the boxes.
