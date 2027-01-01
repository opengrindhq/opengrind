## Try every way to keep half

Removing a value from one list may not matter, because the other list can still hold a copy. So the two cuts can't be judged one at a time.

The simplest way is to try them all. Removing half of a list is the same as choosing which half stays. List every half the first list could keep, and every half the second could keep. Put each pair of halves into one set and measure it.

The picture below does this on the first example. Each list has 4 entries, so it can keep half of them in 6 ways. Each step fills one row of the grid.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. But the grid explodes. With 20 entries per list there are 184,756 rows and as many columns. The time grows about as fast as O(4^n). Storing every half takes O(2^n × n) space.

## Keep values only one list has first

Think of each list as having `n / 2` places to fill. A second copy of a value adds nothing, so only the different values matter. They come in two kinds:

- **Own values** are in one list only. If that list doesn't keep one, it is lost.
- **Shared values** are in both lists. A place in either list will do.

So a shared value can wait. Fill each list's places with its own values first, as many as fit. Then give the places left over to shared values, one copy each. Always taking the choice that can't hurt later is called a greedy algorithm.

The picture below returns to the first example. Watch the orange 6. Both lists fill up with blue values, so it finds no place.

<figure data-figure="all-full"></figure>

The answer is 4, the same as the grid found. Every place holds a different value, so no set can be larger.

Places can also be left over. In the fourth example, the picture below, the first list has more values of its own than places. The second has only one, the 9, so it has room to spare.

<figure data-figure="spare-places"></figure>

The first list can't borrow the second's empty places. One of 3, 8, 5 and 1 is lost, though a grey place stays unused.

The code never picks the values. It counts each kind, and a set for each list does the counting.

### Why own values go first

Suppose the first list keeps a shared value while one of its own is left out. Swap them. The set gains the own value and loses at most the shared one, so it never shrinks. Repeat the swap until no such case is left. Some best answer therefore fills its places with own values first.

After that, each spare place can add at most one new value, and only a shared one. So the smaller of `spare` and `shared` is the most we can add.

### The cap belongs to each list

A tempting shortcut counts the different values in both lists and caps the total at `n`. On `first = [1, 2, 3, 4]` and `second = [5, 5, 5, 5]` that gives 4. But the first list keeps only 2 values, and the second can add only the 5. The answer is 3. Cap each list at `n / 2` separately.

### Cost

Building the two sets and counting the shared values touches each entry a constant number of times. That is O(n) time on average. The sets hold at most `2n` values, so the space is O(n).
