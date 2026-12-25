## Memoised search over used dots

A pattern can wander over the grid in any order. But some moves are blocked, and which ones are blocked changes as dots get used.

### Try every pattern

The simplest way is to build every pattern. Start on each dot, then try every unused dot as the next one. Skip a move when it passes over an unused dot. Count each pattern whose length is from `m` to `n`, then take the last dot back and try another. This is called backtracking.

It is correct, because no valid pattern is skipped. For lengths 1 to 9 it builds all 389,497 of them, one by one. For each it tries nine next dots, about 3.5 million checks in all. The grid never grows, so that is easily within the limits. But most of the work is repeated.

### Which dot is in the way?

Every search needs the same check, so do it once for every pair of dots. If the two row numbers add up to an even number, and the two column numbers do too, there is a dot exactly halfway. That is the middle dot. Otherwise the line slips between the dots.

The picture below runs this on every dot. Watch the diagonals: the centre is a middle dot too.

<figure data-figure="middle-dots"></figure>

### The insight

**The ways to finish a pattern depend only on the dots used and the current dot, not on their order.** The current dot is the one the pattern stands on. The rule never asks how we got there.

In the picture below, two orders use the same dots and stop on the same one. Watch the green dots and the crosses.

<figure data-figure="same-finish"></figure>

So for each set of used dots and each current dot, keep a list (`counts` in the code). Entry `t` is the number of ways to add exactly `t` more dots. When the same pair comes up again, read its list. Keeping answers like this is called memoisation.

To build a list, start with 1 for stopping here. Then take each allowed next dot. Moving there adds one dot, so its list goes in one place further right.

The picture below does this near the end of a pattern, with three dots left. Purple boxes are lists read again.

<figure data-figure="finish-counts"></figure>

The code holds a set of used dots as one number, where bit `d` is 1 when dot `d` is used. That is a bitmask, and it makes the set easy to look up.

### Add up the starts

A pattern of `length` dots is one starting dot and `length - 1` more. So read entry `length - 1` for each of the nine starts, and add. The picture below does it for the first example, `m = 2, n = 2`. Its last frame shows the longest patterns: the nine-dot count, 140,704.

<figure data-figure="start-totals"></figure>

The range is a loop over the lengths. When `m` is greater than `n` the loop never runs, and the answer is 0.

### Why it's correct

Every pattern has one starting dot and one next dot at each step. So it is counted along one path only, and exactly once. A saved list is safe to reuse, because every later move depends on the same two things.

The check on the middle dot is where near misses fail. With no check at all, patterns of three dots come to 504 instead of 320. With a check on rows and columns only, 1 to 9 jumps over an unused 5. Lengths 1 to 4 then give 2,297 instead of 2,009.

### Cost

The current dot is one of 9, and each of the other 8 is used or not. That is at most 9 × 2⁸ = 2,304 lists, and the search meets 2,095 of them. Each list looks at 9 next dots and adds at most 9 entries for each. So the whole search takes at most 2,095 × 81, about 170,000 steps.

That is 2,095 lists in place of 389,497 patterns. The list always covers every length, so a very short range such as `n = 2` gains nothing. The memory is one list of ten entries for each pair.
