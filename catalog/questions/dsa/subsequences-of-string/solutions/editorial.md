## Keep or drop each letter

Every subsequence is decided one position at a time. For each letter you either keep it or drop it. A string of n letters has 2^n choices in total. The choice that keeps nothing is the one answer we skip, so there are 2^n - 1 non-empty subsequences.

Walk the positions from left to right. At each position, try dropping the letter first, then keeping it. Once you pass the last position, whatever you kept is one subsequence. Record it unless nothing was kept. When a branch finishes, remove the letter you kept so the next branch starts clean.

Because the kept letters stay in order, each recorded string is a valid subsequence, and each choice of positions is visited exactly once.

On the first example, `s = ba`:

- Drop `b`, drop `a`: nothing kept, skip.
- Drop `b`, keep `a`: record `a`.
- Keep `b`, drop `a`: record `b`.
- Keep `b`, keep `a`: record `ba`.

That gives `a`, `b` and `ba`: three answers, which is 2^2 - 1.

Complexity: time O(n * 2^n), since there are 2^n leaves and each recorded string takes up to n characters to build. Space is O(n) for the recursion and the current letters, not counting the output, which can itself hold up to 2^n strings.

The limits are small. At 16 letters there are 65,535 answers, so this direct enumeration is the expected solution. Every answer has to be listed, so there is no shortcut to a smaller output.
