## Walk the pushes with a real stack

At almost every moment there are two moves: place the next value, or remove the top one. The two lists don't say which move came when.

We could try every mix of moves and see whether one gives `popped`. Four values can already come out in 14 different orders, and ten values in 16,796. With 1,000 values we can't try them all. We need a way to know the right move each time.

### When to remove, and when to wait

A stack gives up only its top value. So compare the top with the value `popped` wants next.

**They differ.** The top can't leave yet, because `popped` wants another value first. Place the next value.

**They match.** Remove the top now. Every value not placed yet must leave after this one. Placing one first would only put it in the way.

So there is never a real choice, and one walk through `pushed` is enough. After each value placed, keep removing while the top matches. The answer is `true` if every value has left at the end.

The picture below walks the first example. Blue values are waiting on the stack. Watch 7: it goes in first, waits under 3 and then 9, and leaves the moment it is wanted.

<figure data-figure="walk"></figure>

Acting out a process move by move like this is called simulation.

### When the answer is false

In the second example, `popped` wants 9, then 7, then 3. But 3 was placed after 7, so it lies on top of 7. The picture shows the walk reach that point.

<figure data-figure="stuck"></figure>

More values can still be placed, but they only go on top. So 7 never gets out, and the walk ends with values left on the stack.

### Keep looking after a removal

Removing one value uncovers another, and `popped` may want that one next. So the removal needs a `while`, not an `if`. The version below looks only once after each value it places. On the first example it leaves 7 on top when 7 is wanted, and then 5 covers it.

<figure data-figure="one-check"></figure>

It fails on `pushed = [1, 2, 3]` with `popped = [3, 2, 1]` too, because all three values must leave after the last one is placed.

### Why it is correct

If the walk ends with every value removed, it has shown a real sequence of moves, so `true` is right.

If it ends early, no other sequence works either. Each removal was forced, because placing another value would have covered the one wanted. Each wait was forced too, because the top was not the value wanted. So any sequence that gives `popped` would have to make these same moves, and they got stuck.

This argument needs the values to be distinct. With repeats, the same number could be on top now and also come later, and then waiting may be the right move.

### Cost

The `while` sits inside a `for`, but each value is placed once and removed at most once. That is at most `2n` moves for `n` values, so O(n) time. The stack may hold all the values at once, so it takes O(n) space.
