## Find the middle position

Copying a list without one element is easy. What needs care is which element is the middle, because an even count has two.

One slow way is to act it out on a copy of the stack. Take one element off each end, again and again, until one or two are left. The first of those is the middle. But taking the bottom off a list moves every other element down one position. With 100,000 elements, that is about 50,000 rounds and 2.5 billion moves.

We don't have to play those rounds, only count them. Each round takes exactly one element from below the middle. So the number of rounds is the middle's position, counted from 0. The picture below plays the rounds on six small stacks. Watch how many elements are crossed out to the left of each middle.

<figure data-figure="pairs"></figure>

So the position is `(n - 1) / 2`, rounded down. In the code this is `mid`.

Now read the stack once, from the bottom to the top. Copy each element to a new list, except the one at position `mid`. The picture below does this for the second example.

<figure data-figure="copy"></figure>

### Why it's correct

An odd `n` leaves one element after the rounds, so `n - 1` elements were taken off in pairs. That is `(n - 1) / 2` rounds. An even `n` leaves two elements, so there were `(n - 2) / 2` rounds. For an even `n`, `(n - 1) / 2` ends in a half, and rounding it down gives the same number. So one formula covers both cases.

The loop meets position `mid` exactly once. So one element is skipped, and the others are copied in their old order.

A stack of one needs no special case. Its `mid` is 0, so its only element is skipped and the result is empty.

### Two near misses

The first is to halve `n` instead of `n - 1`. An odd count hides the mistake, because both give the same position. With an even count, it picks the second middle. The picture below runs it on `[2, 9, 4, 1]`.

<figure data-figure="second-middle"></figure>

The second is to look for the middle's value instead of its position. In `[6, 3, 6, 4, 9, 1]` the middle is the 6 at position 2. Removing the first 6 we find takes the bottom element instead.

### Cost

Finding `mid` is one sum. The loop reads `n` elements and copies `n - 1` of them, so the time is O(n). The new list takes O(n) space.

### With only push and pop

Some interviewers don't let you read the stack by position. Then pop the elements above the middle and push each one onto a spare stack. Pop the middle and drop it, then push the spare elements back. That is still O(n) time and O(n) space.

Recursion can play the part of the spare stack: each call holds one popped element. A stack of 100,000 then needs about 50,000 calls inside each other, which is deeper than Python allows by default. Plain Python stops with an error.
