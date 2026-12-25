## Try every pair of boxes

Alice and Bob each give one box, and both totals change at once. So we can't pick her box without thinking about his.

The simplest way is to try every trade. When Alice gives a box of `a` candies and gets one of `b`, she loses `a - b`. Bob gains the same `a - b`. One total falls and the other rises, so the gap between them closes by twice that amount, `2 * (a - b)`.

The trade works when that closes the whole gap. The picture below runs this on example 4, where Alice holds 29 candies and Bob holds 23. The grid has a cell for every trade: the row is Alice's box, the column is Bob's. Each step writes how much one trade closes the gap. Watch for the cell that reads 6.

<figure data-figure="every-trade"></figure>

It is correct, because it tries trades until one works, and the input promises that one does. With `n` boxes for Alice and `m` for Bob, it takes O(n·m) time and O(1) space. At 10,000 boxes each, that is up to 100 million trades. Each check settles only one cell.

## Look up the partner box

Whatever Alice loses, Bob gains. So the two totals must meet in the middle, and each side covers half the gap.

<figure data-figure="half-gap"></figure>

That fixes the trade. Alice's box must be bigger than Bob's by exactly half the gap: `a - b = half_gap`. Once we pick `a`, only one size can come back: `b = a - half_gap`.

So there is no need to try her box against each of his. Ask one question: does Bob have a box of that size? Put Bob's sizes in a set, which answers that in about one step.

Then go through Alice's boxes. For each one:

1. Work out the size she needs back.
2. Look it up in the set.
3. If Bob has it, return the two sizes. If not, move on to her next box.

The picture below runs this on the same boxes. Watch the grid: a lookup that finds nothing crosses out a whole row, every trade that gives that box.

<figure data-figure="partner"></figure>

A set that finds a value directly, without scanning, is called a hash set.

### Why nothing is missed

Every working trade gives one of Alice's boxes, and we ask about each of them in turn. A box is passed over only when the one size it needs is not in Bob's list. So the first hit is a working trade, and we can't miss them all.

Half the gap is always a whole number here. A working trade closes the gap by `2 * (a - b)`, which is even.

### Two near misses

Using the whole gap goes wrong on the same example. The gap is 6, so the 10 would look for a 4. Bob has one, but after that trade Alice holds 23 and Bob holds 29. The gap has only changed sides.

The sign matters too. When Bob holds more, the gap is negative, and `a - half_gap` is bigger than `a`. That is right: Alice needs a bigger box back. In example 1 the gap is -2, so she gives 2 and gets 3.

### Cost

Adding up the totals and building the set reads each box once or twice. Then each of Alice's boxes takes one lookup, which is constant time on average. That is O(n + m) time. The set can hold every one of Bob's sizes, so it takes O(m) space.
