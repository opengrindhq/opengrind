## Try every removal

A bracket that needs removing looks like any other bracket. Whether it has a partner depends on the rest of the string.

The simplest way is to try every set of brackets to remove. For each set, read what is left with a count of the open brackets. The string is valid when the count never falls below zero and ends at zero. Keep the valid string with the fewest removals.

The picture below runs this on the first example. It has 3 brackets, so there are 8 sets.

<figure data-figure="every-set"></figure>

It is correct, because a set is skipped only when it can't beat the best so far. But each extra bracket doubles the sets. With `m` brackets that is O(2^m · n) time, and O(n) space for the string being built. Forty brackets already make about a trillion sets.

## Two passes

Read the string from the left and count the opening brackets that wait for a partner. An opening bracket adds one. A closing bracket takes one away.

When a closing bracket finds the count at zero, nothing before it can be its partner. A later `(` can't help, because it must stand before its `)`. Up to here there is one `)` too many, so we drop this one.

The picture below runs this on `)a((b)(`. Watch the blue squares: they show how many brackets wait after each character.

<figure data-figure="count-waiting"></figure>

At the end, two squares stand over the last character. So two opening brackets are too many. But which two?

Drop them from the right. After the rightmost `(` there are only closing brackets and letters, so nothing after it adds to the count. The picture below shows each drop.

<figure data-figure="drop-from-right"></figure>

The second drop is the one to look at. That `(` stands right before `b)`, but dropping it breaks nothing. The `)` still finds the earlier `(`.

### Why the string left is valid

After the first pass, the count never falls below zero. Dropping a `(` lowers the count by one from that place to the end.

Take the rightmost `(`. From there on the count only falls, so its lowest point is its last value. That value was at least one, because some `(` was still too many. One less is still zero or more, so no `)` loses its partner. The same holds for the next drop, until the count ends at zero.

Dropping from the left has no such promise. The picture below drops the same number, starting with the first.

<figure data-figure="drop-from-left"></figure>

The test `trap-first-open`, `()(`, catches this mistake: it leaves `)(`.

### Why no fewer will do

Cut the string just after the last closing bracket the first pass drops. The count is zero there. So the left part has more `)` than `(`, by exactly the number dropped. The start of a valid string never has more `)` than `(`, so that many must go.

The right part has more `(` than `)`, by exactly the final count. The end of a valid string never has more `(` than `)`, so that many must go too. The two passes remove exactly that.

### Cost

Each pass reads each character at most once, so this is O(n) time. The marks for dropped brackets and the string we build take O(n) space.
