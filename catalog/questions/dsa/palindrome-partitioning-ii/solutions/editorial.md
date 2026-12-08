## Try every set of cuts

Each gap between two letters is either cut or not, so a string of n letters has 2^(n-1) cut plans. Check each plan's pieces and keep the one with the fewest cuts. Every piece is checked again each time, and nothing is remembered between plans, so this is O(2^n · n) time. It is far too slow once n passes about twenty.

## Grow palindromes from each centre

Keep a list `cuts`, where `cuts[r]` is the fewest cuts that split the first `r + 1` letters into palindromes. Start with `cuts[r] = r`, which is the cut after every letter.

Now a palindrome that ends at letter `r` and starts at letter `l` can be the last piece. Before it there are `cuts[l - 1]` cuts, and the piece adds one more, so `cuts[r]` can be `cuts[l - 1] + 1`. If the palindrome starts at the very first letter, it needs no cut at all.

To find every palindrome, grow outward from each centre. A centre is a single letter (an odd palindrome) or the gap between two equal letters (an even one). Each step outward checks one more pair of letters. Process the centres from left to right. A palindrome ending at `l - 1` is always found from a centre to the left of the one that finds `[l, r]`, so `cuts[l - 1]` is already final when it is used.

Walk through `s = "aabbc"`, which needs 2 cuts. Start with `cuts = [0, 1, 2, 3, 4]`.

- Centre at 0 (`a`) finds `a`, with no cut before it: `cuts[0]` stays 0.
- Centre between 0 and 1 finds `aa`, starting at the first letter: `cuts[1]` becomes 0.
- Centre at 2 (`b`) finds `b`: `cuts[2]` is `cuts[1] + 1 = 1`.
- Centre between 2 and 3 finds `bb`: `cuts[3]` is `cuts[1] + 1 = 1`.
- Centre at 4 (`c`) finds `c`: `cuts[4]` is `cuts[3] + 1 = 2`.

The answer is `cuts[4] = 2`.

Each centre grows at most n steps, and there are about 2n centres, so the time is O(n²). The space is O(n) for the list.
