We can't see the formula, so we can't solve for `x` and `y`. All we can do is call the function. There are a million pairs to ask about.

## Try every pair

Call the function on every `x` and every `y` from 1 to 1000, and keep the pairs that give `z`. The picture below does that on the second example, where `z` is 20.

<figure data-figure="every-pair"></figure>

No pair is skipped, so no answer is missed. It takes 1,000,000 calls every time: O(N²), with N = 1000. That still runs in time here. But it never uses the one thing we were told, that values rise with `x` and with `y`.

## Binary search each x

Fix one `x`. Its values rise with `y`, so at most one `y` can give `z`. We can search for it by halves, which is binary search. Too big rules out that `y` and every larger one. Too small rules out that `y` and every smaller one.

The picture below searches for `x = 1`. Watch the range between `low` and `high` shrink.

<figure data-figure="halving"></figure>

One `x` takes at most ten calls, so the whole search takes at most 10,000. That is O(N log N) calls.

It still wastes something. For `x = 1`, the search saw that `y = 7` is too big. A larger `x` makes the value bigger still, so `y = 7` is too big for all of them. Yet every search starts from 1 to 1000 again.

## Walk from the top right corner

We want one call to help with every other row too. That depends on which pair we call. The picture below tries two corners of the grid of pairs.

<figure data-figure="corners"></figure>

At `x = 1` and `y = 1000`, `x` can only go up and `y` can only go down. So every result rules something out:

- **Too big:** a larger `x` only makes it bigger, so this `y` is finished. Move `y` down.
- **Too small:** a smaller `y` only makes it smaller, so this `x` is finished. Move `x` up.
- **A match:** keep the pair. The rest of its row is smaller and the rest of its column is bigger, so both are finished. Move both.

What is left is a smaller grid, and we stand at its top right corner again. The same three rules hold there. The picture below walks the second example. Watch the crosses: they are pairs we never had to call.

<figure data-figure="walk"></figure>

This is often called the staircase search, a form of two pointers.

### Why nothing is missed

The walk rules out a pair only when it is surely too big or too small. A match is always kept. When `x` or `y` leaves its range, no pair is left. If the target can't be reached, as in the third example, `y` runs all the way down and the answer is an empty list.

Two slips lose answers. The first is to return at the first match. On `sum-two-answers`, 1 + 2 and 2 + 1 both give 3.

<figure data-figure="stops-early"></figure>

The second is to stop once `x` passes `y`. That trusts a symmetry nobody promised. On `cube-plus-y-swap`, the formula cubes `x` and adds `y`, so (2, 1) gives 9 but (1, 2) gives 3.

<figure data-figure="stops-past-y"></figure>

### Cost

Each call finishes at least one `x` or one `y`, and there are 1000 of each. So the walk makes fewer than 2000 calls: O(N) time. It made 1,005 on the second example, where the brute force made 1,000,000. Apart from the answers, it stores only `x`, `y` and one value.
