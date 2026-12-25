## Check every arrangement

Testing one arrangement is easy. The hard part is how many there are: the first position has `n` choices, the next has `n - 1`, and so on.

The simplest way is to write down every ordering and test its positions from left to right. One bad position is enough to reject it.

The picture below does this for `n = 3`. Watch the crossed numbers. Each one is a number that never belonged at that position.

<figure data-figure="every-ordering"></figure>

It is correct, because no ordering is skipped. But there are `n!` orderings, and each takes up to `n` tests. That is O(n! × n) time and O(n) space. For `n = 15` it means over a trillion orderings.

## Place numbers position by position, with backtracking

When 3 can't stand at position 2, every ordering that puts it there is hopeless. So don't build them.

Fill position 1, then position 2, and so on. At each position, place only a free number that fits. When the choices run out, take the last number back and try the next one. This is called backtracking.

The picture below shows the search as a tree of calls, again for `n = 3`. A path from the top down to a green box is one beautiful arrangement. Watch the two orange boxes.

<figure data-figure="search"></figure>

It is correct, because a number is left out only when it breaks the rule. The space is O(n), for the used numbers and the depth of the calls.

The time is at most about `n!`, but few numbers fit each position, so the real count is far smaller. For `n = 15` the search makes 747,961 calls, which is fast enough here.

Still, it repeats work. One orange box placed 1 then 2. The other placed 2 then 1. Both have position 3 next and 3 free, and the search finishes both from scratch.

## Count by set of used numbers

**Two orders that used the same numbers can be finished in exactly the same ways.** The next position is the same, and so are the free numbers. So we don't need the orders. We need one count for each set of used numbers.

Store a set as a bitmask, a whole number whose bits say who is in it. Bit `v - 1` is 1 when number `v` is used, so `{1, 3}` is `101`. Then `ways[mask]` is the number of ways to fill the first positions with exactly that set. The next position is the number of used numbers plus one.

Each set hands its count on. For every free number that fits the next position, add the count to the set that includes it.

The picture below runs this for `n = 3`. Watch the box `{1, 2}`: both orange boxes of the search meet in it, and it is finished once.

<figure data-figure="used-sets"></figure>

Keeping a count for each small set and building larger ones from it is dynamic programming over subsets, or bitmask DP.

### Why it's correct

An arrangement fills its positions in one order only, so it follows one path of arrows from the empty set to the full one. It is counted exactly once.

The order of the walk is safe too. Adding a number turns a 0 bit into a 1, so the mask gets larger. Going through the masks from 0 up, a count is always complete before it is handed on.

The last position needs its test like any other. It has only one number left, so it is tempting to accept it. For `n = 4` that returns 10, but the answer is 8.

### Cost

There are 2ⁿ sets, and each looks at `n` numbers. That is O(2ⁿ × n) time, about half a million checks for `n = 15`. The counts take O(2ⁿ) space.
