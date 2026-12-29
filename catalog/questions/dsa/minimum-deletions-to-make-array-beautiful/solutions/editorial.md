## Keep a pair-building list

One deletion moves every number after it, so it changes all the later pairs. That makes it hard to say which numbers are in the wrong place.

The slowest way is to try every set of deletions and keep the smallest that works. But `n` numbers can be deleted in 2ⁿ ways, and 40 numbers already give about a trillion. We need to settle each number once, from left to right.

So think about what is kept, not what moves. The kept numbers fill pairs in order: first number, second number, first, second.

### When should a pair end?

Take `[8, 8, 3, 3, 5, 5]`. The first pair starts with 8. The next number is 8 too, so it can't be the partner. The first number that can is a 3.

Should we take that 3, or wait for a later number? The picture below tries both.

<figure data-figure="earliest-finish"></figure>

**End each pair at the first number that differs from its first one.** No pair can end sooner, because everything before that point is equal. Ending later only leaves fewer numbers for the pairs that follow.

### One pass

That gives a rule for each number `x`:

- **No number is waiting.** `x` starts a new pair. Keep it as `opener`.
- **`opener` is waiting and `x` differs.** `x` ends the pair. Keep it.
- **`opener` is waiting and `x` is equal.** Delete `x`.

We don't have to store the kept numbers. Only their count, `kept`, matters: when it is odd, a number is waiting.

The picture below runs this on the same list. Watch the orange cell: it is the number waiting for a partner.

<figure data-figure="fill-pairs"></figure>

At the end, one number may still be waiting. Half a pair can't stay, so that is one more deletion.

### Why it deletes the fewest

After every pair, this pass has read no more of the list than any other plan with as many pairs. So it always has at least as much list left, and it makes the most pairs possible. The most pairs kept means the fewest numbers deleted.

Always taking the choice that is best right now, and never going back, is called a greedy approach. It works here because ending a pair early never costs anything later.

### The trap: equal neighbours

Two equal neighbours are a problem only when they share a pair. In `[1, 2, 2, 3]`, the first 2 ends one pair and the second 2 starts the next. The picture below shows a pass that forgets this.

<figure data-figure="equal-neighbours"></figure>

Checking the pairs of the original list goes wrong as well. In `[5, 5, 6, 6, 7, 7]` all three pairs are equal, so it looks as if three numbers must go, and a fourth to make the length even. But deleting one 5 shifts the rest, and the pairs become 5 and 6, then 6 and 7. The answer is 2.

### Cost

Each number is read once and compared with one other, so this is O(n) time. We store one number and two counts, so it is O(1) space.
