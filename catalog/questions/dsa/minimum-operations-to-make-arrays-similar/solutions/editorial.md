## Match sorted odd values and sorted even values separately

We can't tell which value of `nums` should become which value of `target`. A bad choice of partners costs extra operations.

We could try every way to pair them up. But 10 values already have over 3 million pairings, and the lists can hold 100,000. We need a rule that picks the partners for us.

Call the distance between a value and its partner their **gap**. An operation moves two values by 2 each, so it closes at most 4 of the total gap. So we want the pairing with the smallest total gap.

### Which values can be partners

It's tempting to sort both lists and pair them by position. The picture below tries that on `nums = [1, 1, 4]` and `target = [1, 2, 3]`. Watch the colours in each column.

<figure data-figure="mixed"></figure>

Adding or subtracting 2 never turns an odd value even. So **odd values can only become odd ones, and even values even ones**. Whether a number is odd or even is called its **parity**. We have two separate problems, one for each parity.

### The best pairing inside a group

Take the odd values of the first example, 5 and 9, which must become 1 and 7. The picture below starts with the pairing that sends 5 to 7 and 9 to 1. Each gap is drawn as a walk.

<figure data-figure="crossing"></figure>

So a best pairing never needs a crossing. Without crossings, the smallest value goes with the smallest target, the next with the next, and so on. That is what sorting gives. Changing a best answer into ours without losing anything is an **exchange argument**.

The picture below runs the whole method on the first example. Watch the total row grow as each pair is added.

<figure data-figure="in-order"></figure>

### Why dividing by 4 is exact

The total gap is 12. An operation closes at most 4, so we need at least 3. But can every operation really close a full 4?

It can. An operation keeps the sum of `nums`, so that sum must already equal the sum of `target`. While some value is too low, another must be too high. Raise the low one and lower the high one. Every gap is even, so a move of 2 never overshoots.

The picture below does this for the first example.

<figure data-figure="closing"></figure>

So the answer is the total gap divided by 4, and the division leaves no remainder.

### The traps

**Dividing each gap by 4 before adding.** The gaps 2, 4, 4 and 2 would give 0 + 1 + 1 + 0 = 2, but the answer is 3. Half of one operation can close part of one gap, and the other half part of another. Add first, then divide once.

**Pairing in the order given.** Splitting by parity isn't enough. If `nums` is `[10, 8, 6, 4, 2]` and `target` is `[2, 4, 6, 8, 10]`, nothing needs to change. Without sorting, the total gap is 24 and the result is 6.

**A total that is too small a type.** With 100,000 values up to 1,000,000, the total gap can reach about 50 billion. C++ and Java need a 64-bit total.

### Cost

Splitting the lists and adding the gaps take O(n) time. Sorting takes O(n log n), so that is the total. The sorted groups take O(n) space.
