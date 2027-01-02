## Build every size list

Listing the splits of 6 items by hand is easy. The hard part is that for 1,000 items the count can have more digits than a 64-bit number holds. That is why we return it modulo 1,000,000,007.

Start with the simplest way: build every list and count them. Pick the first group's size, then the next, never going down. The last group gets no choice, because it takes all that is left.

How big can the next size be? Every later group must be at least as big. So with `groups` groups still to fill, the size is at most `left // groups`.

The picture below splits 6 items into 3 groups. Each line down is labelled with the size picked. Watch each finished list appear in the grid at the bottom.

<figure data-figure="every-list"></figure>

It is correct, because each list has one order that never goes down, and we build only that one. But it counts the answer one list at a time. Splitting 100 items into 10 groups already gives 2,977,866 lists.

Time is O(k · answer), where the answer is the count before the modulo. Space is O(k), because the calls go `k` deep.

## Table over total and group count

We need to count many lists at once, without building them. So look at the smallest group, which comes first. It tells us one of two things.

- **It is 1.** Remove that group. What is left is any split of one item fewer into one group fewer.
- **It is 2 or more.** Then every group can lose one item and still not be empty. What is left is any split of `groups` items fewer into the same number of groups.

The picture below shows both kinds for 6 items in 2 groups.

<figure data-figure="two-kinds"></figure>

Each kind leaves a smaller question of the same form. So a count is the sum of two smaller counts:

`ways(total, groups) = ways(total - 1, groups - 1) + ways(total - groups, groups)`

Keep the counts in a table, with a row for each total and a column for each number of groups. Both cells we need are in earlier rows, so fill it from the top down. Solving small cases first and reusing them is called dynamic programming.

The picture below fills the table for 6 items in 2 groups. The blue cell drops a group of 1. The orange cell takes 1 from each group.

<figure data-figure="fill"></figure>

The table starts with one cell that isn't 0: no items in no groups is 1 way, the empty list. Every other count grows from it. Leave it at 0 and every answer is 0, even for `n = 1, k = 1`.

### Why each list is counted once

Every list is one kind or the other, never both. And each step can be undone. Put a group of 1 back at the front, or give one item back to every group, and you have the list you started from. So the lists of each kind match the smaller lists one for one.

### Near-misses

- Counting ordered splits with a binomial coefficient counts 3, 5 and 5, 3 as two. For `n = 8, k = 2` it gives 7, but the answer is 4.
- Counting as if paying `n` with coins of values 1 to `k` also accepts fewer than `k` groups. For `n = 2, k = 2` it gives 2, but the answer is 1.
- With more groups than items, `total - groups` is negative. Stop the inner loop at `min(total, k)`. Those cells keep their 0.
- Reduce every sum, not just the last one. Otherwise the counts for `n = 1000, k = 500` overflow in C++ and Java, and lose digits in JavaScript.

### Cost

There are about `n · k` cells, and each is one addition. That is O(n · k) time and O(n · k) space, about a million cells at most.
