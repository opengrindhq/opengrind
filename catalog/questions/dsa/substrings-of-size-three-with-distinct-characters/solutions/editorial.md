## Slide a length-three window

We must find every substring of three letters, miss none, and spot any repeated letter inside it.

The plainest way is to list every substring of every length, and keep those with three letters. A string of 100 letters has 5,050 substrings, and only 98 of them have three letters. In a string of `n` letters there are about n² / 2 substrings, so nearly all of the work is thrown away.

### One window for each start

The length is fixed, so a start is enough to name a substring. Start 0 gives the letters at 0, 1 and 2. Start 1 gives the letters at 1, 2 and 3. We can go straight from one start to the next.

Each such three is called a window, and this is a fixed-size sliding window.

What is left is to check one window. Three letters make only three pairs:

- the first and the second
- the second and the third
- the first and the third

If no pair matches, all three letters differ, and the window counts.

The picture below checks `abacaba`, one row for each window. Watch the rows with orange letters: neighbours never match in this string, but the first and third letters sometimes do.

<figure data-figure="every-window"></figure>

### Why nothing is missed

The last start is `n - 3`, because a window needs two more letters after its start. So the starts from 0 to `n - 3` give every window, each exactly once.

The check is never wrong either. A repeated letter means two of the three letters match, and we compare every pair there is.

If the string has one or two letters, no start has room for a window. The loop doesn't run, and the answer is 0. In `bbbb` every pair matches, so the first comparison already fails each window.

### The traps

**Comparing only neighbours.** It feels like enough, because a match between neighbours is easy to see. But in `aba` the two `a`s are not neighbours. On `abacaba` this check returns 5, and the answer is 2.

<figure data-figure="neighbours-only"></figure>

**Keeping windows in a set.** A set holds one copy of each window, and the question counts every place. In `abcabc` the window `abc` appears twice, so this returns 3, and the answer is 4.

<figure data-figure="kept-once"></figure>

**Stopping one start early.** A loop that ends before `n - 3` misses the last window. On `xyz` it finds nothing, and the answer is 1.

### Cost

There are `n - 2` windows, and each takes at most three comparisons. So the time is O(n). We keep only a count and the three letters of one window, so the space is O(1).

A map of letter counts would also work. For three letters it saves nothing, but it helps when the window is long.
