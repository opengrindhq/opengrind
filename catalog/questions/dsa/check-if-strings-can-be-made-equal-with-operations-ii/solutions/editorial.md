## Swap each letter into place

Any number of moves is allowed, so we can't try every sequence of them. But we can work towards the goal one position at a time.

Keep `s1` as it is, and swap letters in a copy of `s2` until it matches. Position 0 needs the first letter of `s1`. Look for it in the copy at position 0, then 2, then 4. Only those are an even distance away. If we find it, one swap brings it in, and position 0 is settled. Then do the same for position 1, and so on.

The picture below does this on the first example. Watch which positions each swap joins.

<figure data-figure="swaps"></figure>

Changing only `s2` loses nothing. Every move can be undone by making it again. So a move on `s1` can always be replaced by the same move on `s2`.

Sometimes the search finds nothing. The picture below tries to turn `acbdef` into `abcdef`. Position 0 matches, so the search is for position 1.

<figure data-figure="stuck"></figure>

The `b` is right there, one place along. But it is at an even position, and no move can bring it to an odd one. So the answer is `false`.

Each search may look at half of the string. That makes O(n²) time in the worst case, when the letters needed are far away: over a billion looks for 100,000 letters. The copy takes O(n) space.

## Balance the letters in each position group

The failed search shows the rule behind every move. An even gap keeps an even position even and an odd one odd. So each string is really two separate groups of letters, and no letter ever changes group.

Inside a group, any two positions are an even distance apart, so any two letters can be swapped. Enough swaps put a group in any order we like. The order never matters, then. **The strings can be made equal exactly when each group holds the same letters, the same number of times, in both strings.**

So don't swap at all: count. Keep a balance for every letter in each group. A letter of `s1` adds one and a letter of `s2` takes one away. If every balance ends at zero, the groups match.

The picture below counts the first example. Watch a balance leave zero, then come back when the other string has the same letter in the same group.

<figure data-figure="tally-true"></figure>

Now the strings where the search got stuck:

<figure data-figure="tally-false"></figure>

### The trap

With one balance per letter for the whole string, `b` and `c` would cancel out above, and the answer would be wrong. Sorting both strings and comparing them makes the same mistake. It says `true` for `xbcd` and `bxcd`, where the `x` would have to go from position 0 to position 1.

Check both groups, too. In `abcd` and `abcc`, the even positions match and only the odd ones differ.

### Cost

We read each position once and do constant work there, so the time is O(n). The balances are 2 groups of 26 letters, whatever the length, so the space is O(1).
