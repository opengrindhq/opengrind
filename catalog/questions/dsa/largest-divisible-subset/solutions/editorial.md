## Try every subset

Each number has to get along with every other number in the set, so adding one means checking it against all of them.

The plain way is to build every subset, check every pair in it, and keep the largest subset that passes. This is correct, because the answer is one of the subsets.

But each number is either in or out, so `n` numbers have 2^n subsets. Checking one takes up to about n²/2 pairs. The time is O(2^n · n²), and the space is O(n) for the subset being checked. With 1,000 numbers it never finishes.

## Sort, then extend the best chain ending at each value

Most of those pair checks aren't needed. Say 2 divides 4, and 4 divides 20. Then 2 must divide 20 too. So in a valid set sorted from small to large, each value divides the next, and that alone makes every pair pass. Call such a sorted set a chain.

This tells us when a new, bigger value can join a chain: exactly when the chain's last value divides it.

So sort the numbers. For each value, ask for the largest set that ends there, meaning this value is its biggest. Look at the smaller values that divide it, pick the one whose own set is largest, and join that set. If none divides it, the value is a set of 1.

Keep two notes for each position. `size` is how many values its set holds. `prev` is the position of the value it joined, or -1 for none.

The picture below fills both notes for the fourth example. Watch 20: three smaller values divide it. It joins 4, not the closer 5, because 4's set is larger.

<figure data-figure="ending-here"></figure>

This is dynamic programming: each answer is worked out once, from the finished answers to its left.

### Getting the set back

The sizes only say how large the answer is. The links say what is in it. Start at the largest size, take that value, and go to the position in its `prev`. Stop at -1. The picture below does this.

<figure data-figure="walk-back"></figure>

The values come out largest first. The code reverses them, though any order is accepted.

### Why it is right

Every valid set has a biggest value, so it is counted at that value's position. The rest of the set ends at some smaller value that divides it, and we tried every such value. Sorting makes sure their sizes were final before we read them.

### The traps

**Taking each value that fits.** Walk the sorted list and take a value whenever the last one taken divides it. This fails on `[6, 12, 18, 36, 72, 5, 10]`. The picture below runs it. Watch what taking 5 does to the 6.

<figure data-figure="greedy"></figure>

It returns two values, but 6, 12, 36, 72 is valid and has four. Keeping a size for every value avoids choosing too early.

**Skipping the sort.** On `[16, 8, 4, 2, 1]` every divisor comes after the values it divides. A search that only looks left finds sets of 1, but all five numbers belong together.

**Ending at the biggest number.** In the fourth example, 45 is the biggest, but its set holds three values. The set ending at 40 holds four. Start the walk at the largest size.

### The cost

Each value looks at every value before it. That is about n²/2 checks, or 500,000 for 1,000 numbers, so the time is O(n²). Sorting is cheaper, at O(n log n). The sorted copy and the two notes take O(n) space.
