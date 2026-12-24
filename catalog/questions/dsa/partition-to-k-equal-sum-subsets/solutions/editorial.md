## Backtrack over which group takes each number

What each group must add up to is easy: the total divided by `k`. Call it the target. If the division leaves a remainder, or one number is bigger than the target, the answer is `false`.

The hard part is choosing. A number may fit in several groups, and nothing says yet which one is right.

A rule of thumb isn't enough. Say each number, largest first, goes to the group with the smallest sum so far. On `[4, 6, 8, 5, 2, 7]` with two groups, 8 and 5 end up together, and so do 7 and 6. Both groups hold 13, and the 4 fits in neither. The answer should be `true`.

So we make a choice, go on, and take it back if it leads nowhere. This is called backtracking. Place the numbers largest first, since big numbers have the fewest places to go. When a number fits in no group, return to the last choice that has another option.

The picture below runs this on those same numbers. Watch the 7: it fits beside the 8, and four steps later that turns out to be wrong.

<figure data-figure="backtrack"></figure>

One saving is built in. Two groups with the same sum are alike, so a number is tried in only one of them.

This is correct, because every other choice is tried before we give up. But `n` numbers with up to `k` choices each make about O(k^n) placements in the worst case. With 16 numbers and 4 groups that could be billions, though the two shortcuts usually cut it far down. The space is O(n × k): each number being placed remembers which sums it has tried.

## One flag per subset of the numbers

Backtracking repeats itself. It can place the same few numbers in a different order, then search the rest again from the start. What do we really need to remember?

Lay a finished split out in one line, group after group. The picture below does it for the first example. Watch the last row.

<figure data-figure="line-up"></figure>

What the open group holds is the sum so far, modulo the target. The sum depends only on which numbers are used. So **every order of the same numbers leaves the same situation**, and one yes or no covers them all.

That turns the question around. Call a subset of the numbers reachable if they can be laid in a line without any group running past the target. The empty subset is reachable. From a reachable subset, any unused number that fits in the open group's room gives another. The answer is whether the subset with every number is reachable.

A subset is stored as an integer with one bit per number, called a bitmask. Adding a number only makes the integer larger. So going from 0 up, every subset is final by the time we get to it. This is dynamic programming over subsets.

The picture below runs it on three numbers, so eight subsets. Watch the last column.

<figure data-figure="subsets"></figure>

### When the answer is no

A total that divides evenly is not enough. The test `divisible-trap` has a total of 18 for two groups, and every number is below 9. The picture below shows where it gets stuck.

<figure data-figure="stuck"></figure>

### Why it is correct

If a split exists, its line fills one group at a time, so every subset along it gets marked. The other way round, suppose the full subset is marked. Then some line never ran past the target, so it stopped exactly on it every time. Cut the line there, and we have `k` equal groups.

The room check is what makes this work. Without it, a number could spill from one group into the next.

### Cost

There are `2^n` subsets, and each looks at up to `n` numbers: O(2^n × n) time. For 16 numbers that is about a million steps, whatever the values are. A sum and a flag for each subset take O(2^n) space.
