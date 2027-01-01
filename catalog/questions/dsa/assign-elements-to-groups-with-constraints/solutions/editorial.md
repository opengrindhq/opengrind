## Scan the elements for each group

Any element could be the first that fits a group, and nothing in the list tells us where that element is.

The simplest way is to look. Take one group and try the elements in order. An element fits when dividing the group's size by its value leaves no remainder. The first fit has the smallest index, so stop there.

The picture below walks the last example. The grid has one cell for each check: the row is a group, the column an element. A miss is crossed out, and the first fit turns green. Blank cells were never checked.

<figure data-figure="every-check"></figure>

It is correct, because each group stops at its earliest fit. Look at the group of size 5, though. Nothing fits it, so it pays for the whole list. With 100,000 groups and 100,000 elements, that can be 10 billion checks. This is O(n × m) time for n groups and m elements. Beyond the answer itself, it takes O(1) space.

## Best index per divisor, filled from each element value

Turn the question round. Don't ask which elements divide a group. Ask which group sizes an element divides.

That needs no searching. Value 3 divides 3, 6, 9 and so on, so we can jump straight from one to the next. And sizes only go up to the largest group, so we can keep one box for every possible size.

### First, one index for each value

Two elements with the same value divide the same sizes. Only the earlier one can ever be an answer. A value above the largest group divides no group at all.

So one pass over the elements keeps the first index of each value that matters. The picture below shows it. Watch what happens to the second 2 and to the 12.

<figure data-figure="first-index"></figure>

### Then, every value visits its sizes

Now each value offers its index to the sizes it divides, and each box keeps the smallest index offered. Watch box 6 when value 3 arrives: it already holds a smaller index, so it stays. Then value 4 arrives with index 0 and replaces what box 4 and box 8 held.

<figure data-figure="fill-sizes"></figure>

Jumping through the multiples of each number like this is called a sieve.

### Last, the groups read their boxes

<figure data-figure="read-answers"></figure>

Groups of the same size read the same box, so repeated sizes cost one look each.

### Why nothing is missed

If an element divides a size, that size is one of its multiples, so its value visits that box. No other value ever does. The box has then been offered every index that fits, and it kept the smallest.

The comparison matters, because values arrive in order of size, not of index. Suppose each value simply overwrote the box. In `repeated-elements`, groups `[12, 18, 5]` with elements `[6, 6, 5]` still come out right. In `last-match-trap`, group 30 with elements `[3, 2, 5, 1]` would end with index 2, from the 5. The answer is index 0.

### Cost

Let M be the largest group size. Value 1 visits M boxes, value 2 visits M/2, value 3 visits M/3, and so on. Even if every value appears, that adds up to about M log M. For M = 100,000 it is about 1.2 million visits, against 10 billion checks.

Reading the elements and the groups adds n + m, so the time is O(n + m + M log M). The two rows of boxes take O(M) space.
