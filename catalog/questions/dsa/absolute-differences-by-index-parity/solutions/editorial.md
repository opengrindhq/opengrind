## Read the list once

The rule for one group is easy to follow. The difficulty is that the two groups are woven together: the next element in the list always belongs to the other group.

### Pull the groups apart first

The simplest way is to undo the weaving. Copy the elements at even positions into one list, and the elements at odd positions into another. Then walk each list with its own running value.

This is correct, and it is fast: every element is copied once and read once more. That is O(n) time. But the two lists hold a second copy of the whole input, so it also takes O(n) space.

### Two running values are enough

**An element changes only its own group's running value.** The other group's value stays as it was. So the groups can take turns in one walk, and nothing has to be copied.

Keep two running values, one for each group. At position `i`, the remainder `i % 2` picks the group: 0 for even, 1 for odd. The group's first element starts its running value. Each later one replaces it with the absolute difference.

The picture below does this for `[1, 8, 3, 3, 0]`. Watch the arrow: it always starts at the last value of the same group, two columns back.

<figure data-figure="one-walk"></figure>

The time is still O(n). What we save is the space for the two lists.

### Why it's correct

The walk goes from left to right, so each group's elements arrive in their own order. Each one updates its own running value by the rule in the question. At the end, both values are what two separate walks would give.

A list of one element has no odd positions. The odd running value was set to 0 before the walk, and nothing changes it. So `[3]` gives `[3, 0]`.

### Keep the difference absolute

A common slip is to subtract and forget the absolute value. The picture below runs that version on `[2, 1, 5, 0, 1]`.

<figure data-figure="keep-the-sign"></figure>

The first wrong sign spoils every later step of its group. Taking the absolute value once at the end doesn't repair it: that gives 4, and the answer is 2. It has to be taken at every step.

Another slip is to compare an element with the one before it in its group, not with the running value. In the first run above, `[1, 8, 3, 3, 0]`, the even group would end with |3 - 0| = 3. The running value was 2 by then, so the right result is |2 - 0| = 2.

### Cost

Each element is read once, with one subtraction at most, so this is O(n) time. We store two running values and two marks that say whether a group has started. That is O(1) space, however long the list is.
