## Match the first letter with its last copy

Many palindromes can be built from the same letters, and each costs a different number of swaps. We don't know which one is closest.

We could try every order of swaps, one more swap at a time, until a palindrome appears. That is correct, but the number of arrangements explodes. Twenty letters in ten pairs already have over three million palindromes.

So settle one pair of letters at a time instead. The two ends of a palindrome match, so the first letter needs a copy of itself at the far end. **Its last copy is the nearest to that end, so bringing it there crosses the fewest letters.** Each letter crossed is one swap.

Once both ends match, they never move again. Take them off, and the letters in between are the same problem, only shorter.

One letter may have no copy. It must take the centre, because every other place needs a match. Let it wait in front until the other letters mirror each other, then move it past half of them. We can count those swaps at once and take the letter off.

The picture below runs this on example 4, `aecarrc`. Watch the blue letters: they are the ones crossed, so counting them gives the swaps. The bottom row shows where each letter ends up.

<figure data-figure="settle-ends"></figure>

### Why nothing cheaper exists

Could another letter take the ends for less? Look at two pairs, `a` and `b`, with an `a` in front. In a palindrome, one pair must end up inside the other. There are only three orders to start from:

| Order now | Swaps with `a` outside | Swaps with `b` outside |
|---|---|---|
| `abba` | 0 | 2 |
| `abab` | 1 | 1 |
| `aabb` | 2 | 2 |

Keeping `a` outside is never worse. This holds against every other pair, so the first letter can always take the ends. The letter without a copy is forced too: it must stand inside every pair. So every swap we count is one that any palindrome would need. Making the safe choice at each step like this is called a greedy algorithm.

### The trap: the nearest copy

The nearest copy is the easiest to find from the front, but it is the furthest from where it must go. The picture below takes it on `aabaa`, which is already a palindrome.

<figure data-figure="nearest-copy"></figure>

It counts 4 swaps where none are needed. When a letter has more than two copies, the first must match the last.

### Cost

Each step takes off one or two letters, so there are at most about `n / 2 + 1` steps. A step searches the string for the last copy and closes the gap it leaves, which reads up to `n` letters. That is O(n²) time, about two million letter reads for 2,000 letters. The copy of the string takes O(n) space.
