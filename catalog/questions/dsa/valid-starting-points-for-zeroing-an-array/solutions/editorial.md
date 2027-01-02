## Simulate every start

The pointer goes back and forth many times, so it is hard to see where it will leave the list. The direct way is to follow the rules and find out.

A choice is a start and a direction. For each one, take a fresh copy of the list and walk the pointer until it leaves. If every cell is then 0, count the choice.

The picture below makes both walks on the first example. Lowering a cell and turning around is a **bounce**. Watch where the pointer goes after each one.

<figure data-figure="walk"></figure>

Here both directions are valid. Often they are not. The next picture runs all four choices on `nums = [4, 0, 2, 0, 1]`, one row for each.

<figure data-figure="every-choice"></figure>

This is correct, because it does exactly what the rules say. But each walk can have as many bounces as the sum of the values, `S`. Each bounce may cross most of the list, and there are up to `2n` walks. That is O(n² × (S + 1)) time. With 20 cells of 100, then 60 zeros, then 20 more cells of 100, it makes about 38 million moves. The copy takes O(n) space.

## Compare the two sides of each zero

Look at the bounces again. At the start, the pointer stands between two sides. It crosses zeros until it meets the nearest cell above 0, then bounces. Behind it there are only zeros, all the way to the nearest such cell on the other side. So that is where the next bounce happens.

The two sides take turns, and each turn takes 1 from a side's total. How that total is spread over the cells doesn't matter.

The picture below lines up the bounces of four walks. Watch which side gets the last turn.

<figure data-figure="turns"></figure>

The pointer leaves as soon as it faces an empty side. For a valid choice, the other side must be empty too. That gives three cases:

- **Equal totals:** both directions are valid, so add 2.
- **One apart:** only heading to the larger side first is valid, so add 1.
- **Two or more apart:** neither direction is valid, so add 0.

So no walk is needed, only two totals for each zero. Find the total of the whole list first. Then walk the list once, keeping `left`, the total of the cells already passed. The start holds 0, so `right = total - left`. A total kept up to each position like this is called a prefix sum.

The picture below does this on the same list as before.

<figure data-figure="two-sides"></figure>

### Why nothing is missed

Every start is a zero, and the walk compares at every zero. The turns always alternate, so the two totals alone decide the outcome. A zero at the end of the list needs no special case: its empty side has a total of 0.

### The trap

It is tempting to treat one apart like equal and add 2. On the list above, the test `one-apart-trap`, that returns 2 instead of 1. Cell 1 has 4 on its left and 3 on its right. Heading right first leaves a 1 on the left, as the first row of the grid showed.

### Cost

One pass finds the total and one compares the sides, so this is O(n) time. It keeps a few numbers, which is O(1) extra space.
