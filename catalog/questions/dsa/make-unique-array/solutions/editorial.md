## Look back for an earlier copy

Some values have to lose copies, but which copies, and how many?

Take one value and all its copies. Two of them can't both stay, so at most one does. Keeping one is always allowed. So the first copy of each value stays, and every later copy goes.

That gives a simple test for each element: does an earlier one hold the same value? Look back through the elements before it. Stop at the first match and count one removal. If nothing matches, this is a first copy, and it stays.

The picture below runs this on the fourth example, `arr = [15, 8, 15, 30, 8, 42, 15]`. Each step works down one column of the grid. Watch the columns for 30 and 42: a value with no earlier copy is checked against everything before it.

<figure data-figure="look-back"></figure>

One match is enough. Each element counts once at most: adding one for every match would count the last 15 twice.

When all 5,000 values differ, this makes about 12.5 million checks. That is O(n²) time: twice the elements, four times the checks. It stores only a few variables, so it uses O(1) space.

## Count the distinct values

We don't need to know where the earlier copy is, only whether there was one. A set answers that. It holds each value once, and adding a value it already has changes nothing.

So add every element to a set. At the end, the set holds exactly the copies that stay, one for each different value. Everything else has to go:

`removals = length of arr − size of the set`

The picture below runs this on the same list. Watch the set: it grows only when the value is new. Each time it doesn't grow, one element of the list is crossed out.

<figure data-figure="one-of-each"></figure>

Seven elements went in and the set holds four, so three must go.

### Why this is the minimum

Removing fewer would leave more elements than there are different values. Then two of them would be equal. Removing exactly this many works, because one copy of each value is left.

It doesn't matter which copy stays. Keeping the last 15 instead of the first gives the same count.

### The near miss

It is tempting to count the values that repeat, and remove one element for each. On `[7, 7, 7, 3]` only 7 repeats, so that returns 1. But one removal leaves two sevens. The answer is 2, and the test `triple-trap` catches it.

Counting how often each value appears also works, if you add up each count minus one. That sum is the same subtraction, done value by value.

### Cost

Each element is added to the set once. An add takes constant time on average, because a set finds a value by its hash, a number worked out from the value. So this is O(n) time on average. If every value is different, the set holds all of them, so it is O(n) space.
