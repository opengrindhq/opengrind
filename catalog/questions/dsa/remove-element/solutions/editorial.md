## Remove each copy in turn

Finding the copies of `val` is easy. The hard part is that a list closes up when you take a number out. Everything after the gap moves one place left.

Start with the most direct way. Copy the list, so the input stays as it is. While `val` is still in the copy, find the first one and take it out.

The picture below runs this on the fourth example, `nums = [3, 8, 3, 3, 5, 1]` with `val = 3`. Watch the grid. Blue places were searched. Orange places held a number that had to move.

<figure data-figure="removals"></figure>

Each row of the grid is full, up to the length the list had then. The search covers the front of the list, and the move covers the rest. So one removal costs a trip over the whole list, wherever the copy sits.

With many copies that adds up. A list of 100 copies of `val` takes 100 trips over a list that shrinks slowly. In the worst case this is O(n²) time. The working copy takes O(n) space.

## Copy across the numbers to keep

One trip should be enough, since each number only needs one look. A tempting way is to walk along the list and take out each match on the spot. The picture below runs that version on the same example. It goes wrong.

<figure data-figure="skipped"></figure>

The walk returns `[8, 3, 5, 1]`, with a 3 still in it. After each removal the next number slides into the place we just finished. Then we step past it. The test `adjacent-matches` catches this with `nums = [2, 2, 3]` and `val = 2`.

The trouble comes from changing the list we are reading. So don't take anything out: **copy the numbers that stay into a new list**. The input never moves, so every number is still in its own place when we get there.

Watch `nums` in the picture below. Every box gets one mark, green or crossed out, and no box ever moves.

<figure data-figure="copy"></figure>

Picking out the items that pass a test, in one pass, is called filtering.

### Why it's correct

The loop looks at every number once. A number joins `kept` exactly when it differs from `val`. So every copy of `val` is left out, and every other number is there as many times as it was in `nums`.

The empty list and a list of nothing but `val` need no special case. Nothing is copied, and the answer is an empty list. The numbers also come out in their old order, though the question doesn't ask for that.

### Cost

Each number gets one comparison and at most one copy. That is O(n) time. The new list can hold all `n` numbers, so the space is O(n).
