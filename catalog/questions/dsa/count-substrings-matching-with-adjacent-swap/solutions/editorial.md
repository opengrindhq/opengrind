## Compare each window with u

A window can match in many ways: as it is, or after any one of `m - 1` swaps. Trying every swap on every window repeats a lot of reading.

One look at the window is enough. Read it beside `u` until the first letter that differs. Everything before that point already agrees, so a swap there would only break it. The swap must join the letter that differs with the one after it.

So check whether those two letters are `u`'s pair the other way round. If they are, every later letter must agree, because the only swap is spent.

The picture below runs this on `s = abcbabbc`, `u = abbc`. Watch start 3: its pair can be repaired, but its last letter can't.

<figure data-figure="every-window"></figure>

It is correct, because no start is skipped and only one swap could ever help. But each window reads up to `m` letters. Take 200,000 `a`s, with a `u` of 99,999 `a`s and a final `b`. That is 10 billion comparisons. The time is O(n × m), and the extra space is O(1).

## Rolling hash of u and its swapped versions

Undoing a swap is the same swap again. So instead of swapping letters in every window, swap them in `u`, once. A window matches when it is one of `m` strings: `u` itself, or `u` with one neighbouring pair swapped.

Put those strings in a set and look each window up. That alone is still slow, since writing out `m` strings of `m` letters takes too long. We need a short stand-in for each string.

### A number for a string

Read a string as a number, with one digit for each letter. Decimal digits show why this helps. Take `4173`, and store the number of every prefix: 4, 41, 417, 4173.

- Any piece can be cut out with one subtraction. The middle `17` is 417 − 4 × 100.
- Swapping the middle digits needs only three pieces. `4713` is 4 × 1000 + 71 × 10 + 3.

Letters work the same way, with each letter's code as a digit and base 131. A long string's number would be huge, so we keep only its remainder after dividing by a large prime. This number is called a hash.

The picture below builds the number of each swapped version. Blue and orange come from `u`'s stored values, and only the purple pair is new.

<figure data-figure="swapped-versions"></figure>

### Look up every window

Store the prefix numbers of `s` too. Each window's number is then also one subtraction. As the window slides along, its number costs the same few sums each time, so this is a rolling hash.

<figure data-figure="check-windows"></figure>

### Why it works, and the small risk

Equal strings always get equal numbers, so no matching window is missed. The other direction isn't certain: two different strings could leave the same remainder. This is called a collision. We keep two remainders, by two different primes, and both must agree. That makes an accidental collision very unlikely, though not impossible.

Keep `u` itself in the set. With `s = ab` and `u = b` there is no pair to swap, and the set would be empty. The answer would be 0, not 1.

In C++, Java and JavaScript, the subtraction can go below zero and `%` keeps the minus sign. Add the prime before taking the remainder again.

### Cost

The prefix numbers take one pass over each string. Each swapped version and each window takes constant work, and so does a set lookup on average. That is O(n + m) expected time. The stored numbers and the set take O(n + m) space.
