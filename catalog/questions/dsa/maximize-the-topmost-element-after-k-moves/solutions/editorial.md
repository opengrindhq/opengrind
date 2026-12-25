## Compare the two ways to finish

A large number may sit deep in the pile, or be set aside when the moves run out. Which numbers can really end on top?

The simplest way is to try every play. Each move takes off the top or puts back any number set aside. The picture below draws all of them for the second example.

<figure data-figure="every-play"></figure>

This is correct, but each number set aside adds another choice to the next move. On a long pile, ten moves have 9,496 plays, and twenty have over 23 billion. We need the answer without playing.

### Look at one number at a time

Ask when each number can be on top. The picture below fills in the first example, one row for each number. Watch the red cell in each row.

<figure data-figure="when-on-top"></figure>

A number is on top the moment it is uncovered. One move later it can't be, because that move takes it off or covers it. After that, it can be put back.

So the last move finishes in one of two ways:

- **It puts a number back.** That leaves `k - 1` moves for taking off, so it can be any of the first `k - 1` numbers. Pick the largest.
- **It takes a number off.** Taking off all `k` numbers uncovers `nums[k]`, if the pile is that long. If an earlier move put a number back, the top is one we could have put back last anyway.

The answer is the larger of the two. The picture below does this on a longer pile, with `k = 4`. Watch the 9.

<figure data-figure="two-ways"></figure>

### Why nothing is missed

Go through the pile by position. A number deeper than `k` is still covered, since uncovering it needs more than `k` moves. `nums[k]` is uncovered exactly in time. `nums[k - 1]` is uncovered one move early, so the last move takes it off or covers it. Every number above that can be put back.

The easy mistake is to put back `nums[k - 1]` as well. On `nums = [1, 9, 2]` with `k = 2`, that gives 9, but the answer is 2.

<figure data-figure="too-late"></figure>

When `k` equals the length, the last number is the one we lose. For `[2, 5, 9]` with `k = 3`, the answer is 5.

### The cases to check first

- **No moves.** The top stays `nums[0]`.
- **More moves than numbers.** Take off the whole pile, then put the largest back last. Use up spare moves in pairs: put a number back, then take it off. If one spare move remains, put a different number back just before the largest.
- **A pile of one number.** There is no different number, so that last trick fails. The pile is empty after every odd number of moves, and the answer is `-1`.

The picture below compares a pile of one number with a pile of two.

<figure data-figure="lone-pile"></figure>

### Cost

We read each number at most once, to find a largest. That is O(n) time, however big `k` is. We keep only a few numbers, so the extra space is O(1). The Python code copies the numbers it compares, which takes O(n) space. A plain loop, as in the other three languages, avoids the copy.
