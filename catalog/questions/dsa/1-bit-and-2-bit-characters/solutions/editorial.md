## Parse from the left

The last bit is always 0. That 0 may be a character by itself, or it may be the second bit of `10`. The bit alone can't tell you which.

It is tempting to look one bit back. If that bit is 0, the last 0 does stand alone. A 0 never takes the bit after it, and it always ends its character. But if that bit is 1, there are two cases. The 1 may start a character and take the last 0. Or it may already be the second bit of `11`, and then the last 0 is free.

So the real question is where characters start. We know one start for certain: the first bit. And the first bit of a character tells us its length. A 0 is one bit long. A 1 is two bits long, whatever follows it. Add the length to the start, and we have the next start.

Every start gives us the next one. So walk from the left, and see whether a character starts on the last bit.

The picture below walks the second example, `[0, 1, 0]`. A tinted bit starts a character. A crossed-out bit was taken by the 1 before it. Watch the pointer to the next start.

<figure data-figure="lengths"></figure>

The pointer ends past the list. The 1 took the last bit, so the answer is `false`. The first example goes the same way. Watch the 0 at position 3: it is taken too, so a 0 does not always stand alone.

<figure data-figure="misses"></figure>

The third example, `[1, 0, 1, 1, 0]`, also ends in 1, 0. So the end of the list looks the same as before.

<figure data-figure="lands"></figure>

This time the 1 before the end was already taken. The pointer stops on the last bit, and the answer is `true`. What matters is where the characters start, not what the last bits look like.

In code, `i` is the start of the next character. Its length is `1 + bits[i]`, which is 1 for a 0 and 2 for a 1. The loop runs while `i` is before the last position. Then it checks whether `i` is the last position.

### Why it is right

The first character starts at position 0. After that, each start is fixed by the character before it, so the walk never guesses. It visits every start up to the last position. If it stops on the last bit, a character starts there, and a character that starts with 0 is one bit long. If it goes past, a 1 took the last bit.

### Two near misses

**Looking only one bit back** fails on `[1, 1, 0]`. The bit before the end is 1, so that rule says `false`. But the two 1s are one character, and the answer is `true`.

**Counting all the 1s** and checking for an even count fails on `[1, 0, 1, 1, 0, 0]`. There are three 1s, but the characters are `10`, `11`, `0` and `0`. The answer is `true`.

### Cost

Each step moves at least one bit to the right, so a list of `n` bits takes at most `n - 1` steps. That is O(n) time. Only two positions and a length are stored, so the space is O(1).

This is a greedy left-to-right scan: each start is forced by the one before it.
