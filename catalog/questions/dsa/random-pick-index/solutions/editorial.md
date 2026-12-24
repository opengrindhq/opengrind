## Scan the array on every pick

Finding one index of the target is easy. The hard part is being fair: every match must be equally likely, and you don't know how many there are until you reach the end of the list.

You could collect all the matches and then choose one. But a walk can also choose as it goes, keeping only one answer.

The rule is about how often a new match should win. The second match should win one time in two, and the third one time in three. In general, match number `m` takes the answer with chance 1 in `m`.

The picture below shows why that is fair. It follows six equally likely walks for the target 4 in `nums = [4, 9, 4, 4]`. Watch where the third match gets its share.

<figure data-figure="shares"></figure>

Each new match takes the same part from every earlier one. So they stay equal to each other, and equal to the newcomer.

In code, the new match draws a random number from 1 to `m`, and a 1 takes the answer. The picture below runs three picks this way.

<figure data-figure="scan"></figure>

This is called **reservoir sampling**: a fair choice from a stream whose length you don't know yet.

### The trap: a coin flip

A tempting shortcut lets every later match take the answer on a fair coin flip. That is right for the second match and wrong for the third, as the picture below shows.

<figure data-figure="coin-flip"></figure>

The test `many-picks-same-value` catches it. It makes 4,000 picks with three matches, and the last one comes back half the time instead of a third.

### Cost

Every pick reads the whole list, so it takes O(n) time. With 20,000 numbers and 10,000 picks, that is 200 million steps. A pick adds only a few variables, O(1) space, on top of the O(n) list the object keeps.

## Map each value to its indices, pick from the list

The list never changes between picks, yet the scan finds the same matches again every time. So find them once, in the constructor.

Keep a **hash map**, a table that finds the entry for a key in one step. The key is a value from `nums`, and its entry is the list of indices where that value stands. The picture below builds it.

<figure data-figure="group"></figure>

Now a pick reads one entry and draws one slot in it. Every match fills exactly one slot, so a uniform draw is a fair choice among the matches. The picture below makes the same three picks.

<figure data-figure="pick"></figure>

The scan returned 3, 1 and 0 for these calls, and this run returns 2, 1 and 0. Both are right, because the draws are random.

Two slips to avoid:

- **Returning the slot.** The slot is a position in the group. The answer is the index stored there.
- **Keeping only the first index of each value.** Every answer is valid, but the other matches never come back. `many-picks-same-value` catches this too.

### Cost

The constructor reads each number once, so it takes O(n) time. Every index is stored once, so the map takes O(n) space. Each pick is one lookup and one draw: O(1) time on average.
