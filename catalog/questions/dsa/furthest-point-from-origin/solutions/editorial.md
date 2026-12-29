## Try both directions of every wildcard

An `L` or an `R` leaves no choice. A wildcard can go either way, and the best way seems to depend on all the other steps.

So try both. Take the steps in order. At a fixed step, move the walker. At a wildcard, go left and finish the walk, then come back and go right. Each finished walk gives one distance from `0`. Keep the greatest.

The picture below runs this on the third example, `R_L_R`. Each step finishes one more walk. Watch where the four walks end.

<figure data-figure="every-walk"></figure>

No walk is skipped, so the answer is right. But every wildcard doubles the number of walks. Fifty wildcards make about a million billion of them, which is far too slow. With `w` wildcards the time is O(n · 2^w). The space is O(n), for the walk being tried.

The picture also shows two things. The two walks in the middle fill the wildcards in opposite orders, and both finish on `1`. So the order doesn't matter, only how many steps go each way. And the best walk sent both wildcards the same way.

## Cancel the fixed steps, then add the wildcards

A left step and a right step undo each other, whatever comes between them. Pair them off, and only the extra steps of the longer side are left. That is how far from `0` the fixed steps alone finish: `|left - right|`. We call it the gap.

Now send every wildcard the way those extra steps go. Each one moves the walker one point further, so the answer is the gap plus the number of wildcards.

The picture below counts the same example, one box for each step. Watch the boxes that are still not crossed out at the end.

<figure data-figure="pair-off"></figure>

### Why it's correct

One wildcard changes the distance by one point at most. So no walk can finish further away than the gap plus the wildcards. Sending them all the way the fixed steps lean reaches exactly that.

When the lefts and rights are equal, the gap is 0 and there is no lean. Send all the wildcards the same way, either one. On `RL_` the answer is 1.

### Two traps

**Always sending wildcards right.** The next picture runs that idea on `L_L`, the test `left-then-wildcard`. It returns 1, but the answer is 3.

<figure data-figure="wrong-way"></figure>

**Taking the larger count.** It is tempting to add the wildcards to the larger of `left` and `right`. That forgets the steps the other side undoes. On `LR`, the test `left-right-cancel`, it returns 1, but the walker is back on `0`.

### Cost

The loop reads each of the `n` characters once, so it takes O(n) time. Only three counts are kept, so it takes O(1) space.
