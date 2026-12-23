## Check the answer for each value

The hard part is telling a new value from a repeat. When we reach a 5, have we kept a 5 already?

The simplest way is to look. Build a new list, `kept`. For each value of `nums`, search `kept` for it. If it isn't there, add it.

The picture below walks the first example, `nums = [-3, -3, 0, 5, 5, 9]`. The grid has a column for each value of `nums` and a row for each value kept. A blue cell is a comparison that found two different values. An orange one found a repeat.

<figure data-figure="check-all"></figure>

It is correct, because each value is compared with everything kept until a match turns up. It would even work on an unsorted list. But the columns get taller as `kept` grows. With `n` values in the list and `k` different ones, this is O(n × k) time. Here `k` is at most 201, but with no limit on the values it could be as large as `n`.

## Compare with the last value kept

We haven't used the sorted order yet. In a sorted list, equal values are neighbours. `kept` is sorted too, so its last value is always its biggest.

Now take the next value from `nums`. It can't be smaller than the last value kept, which came before it. That leaves two cases:

- **It is equal.** It is a repeat, so skip it.
- **It is bigger.** Then it is bigger than everything kept, so it is new. Add it.

So one comparison settles each value. The picture below runs this on the same list. Watch the grid: each column after the first now has one coloured cell, and the cells above it are crossed out without being checked.

<figure data-figure="last-only"></figure>

The first way made ten comparisons on this list. This one makes five.

Reading a list with one position while a second marks the end of the result is a form of two pointers. Here the second position is the end of `kept`.

### The first value

When the first value arrives, `kept` is empty and there is nothing to compare with. The first value is always new, so the code checks for an empty list before it reads the last value.

It is tempting to skip `kept` and compare each value with the one before it in `nums`. That works too, except at the first position. In Python, `nums[-1]` is the last value of the list. The picture below runs that mistake on `nums = [4, 4, 4, 4]`.

<figure data-figure="wrapped"></figure>

It returns an empty list, but the answer is `[4]`. Starting with a made-up "last value" such as 0 fails the same way: on `[0, 0, 0]` it drops every 0.

### Cost

Each value is read once and compared at most once, so this is O(n) time. The new list needs O(n) space, since every value may be different.
