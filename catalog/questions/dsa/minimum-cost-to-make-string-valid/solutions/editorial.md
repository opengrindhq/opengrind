## Count leftovers after matching

Any brace can flip, so a string of `n` braces has 2ⁿ sets of flips to try. For 20 braces that is already about a million, and here `n` can be 100,000. We need to know which braces are worth flipping.

One case is quick. Every pair uses two braces, and a flip never changes the length. So a string of odd length can never be valid, and the answer is `-1`.

### Find the braces with no partner

Some braces pair up as they stand. They need no flip. We only care about the others.

Call `{` an opener and `}` a closer. Read from left to right and keep `openers`, the number of openers still waiting for a partner. A closer pairs with one of them if it can. If none is waiting, it has no partner, so add one to `closers`.

The picture below reads `}}{}}{{{`, the fourth example. Watch which braces turn red, and which are still blue at the end.

<figure data-figure="scan"></figure>

This is the greedy way to pair: each closer takes a partner as soon as one is there. A stack of openers would do the same job. All openers look alike, so its size is enough.

### What a flip fixes

The leftovers always look like `}}}{{{`: closers first, then openers. An opener before a closer would have paired with it.

Two leftovers of the same kind need just one flip. `}}` becomes `{}`, and so does `{{`. The next picture flips the leftovers of the same string.

<figure data-figure="flips"></figure>

So each kind costs half its count, rounded up. The answer is `(closers + 1) // 2 + (openers + 1) // 2`.

The length is even, so the two counts are both even or both odd. When both are odd, one `}` and one `{` remain. They face the wrong way, and each needs its own flip.

### Why fewer flips can't work

Every leftover closer stands before every leftover opener. So we can cut the string into two parts, and count what each part needs on its own.

<figure data-figure="fewest"></figure>

The front part needs at least half of `closers`, rounded up. The back part needs at least half of `openers`, rounded up. No flip is in both parts, so the two numbers add. Our flips use exactly that many.

### The traps

**Rounding down.** On `}{` each count is 1, and half of 1 rounds down to 0. But the string isn't valid, and it needs 2 flips.

**Adding the counts before halving.** On `}}}{{{` that gives 6 / 2 = 3. Each side has an odd brace, so the answer is 4.

**Letting `openers` go below zero.** On `}{}{}{}{}{` only the first closer has no partner. With `openers` at -1, the next closer looks left over too, although it has a partner. That returns 3, but the answer is 2.

### Cost

Each brace is read once, with constant work, so this is O(n) time. We store two counts, so it is O(1) space.
