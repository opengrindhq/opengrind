## Try every block length

A string can look repetitive and still not be a repeat. In `abcab` the letters `ab` come back at the end, but no block covers the whole string. So we need an exact test for a block.

Take a copy of the string and move it right by one block. If the string is made of blocks that long, each block now lies under the next one, and they are the same. So the copy agrees with the string wherever the two overlap.

The simplest way is to try every length `k` from 1 up to half the string. A longer block can't fit twice. Two things must hold:

- `k` divides the length, so whole blocks fill the string.
- Every letter equals the letter `k` places before it.

The picture below runs this on `abaababaab`. Each row is the string moved by one more place.

<figure data-figure="every-block"></figure>

This is correct, because no possible length is skipped. Each scan reads up to `n` letters, and only lengths that divide `n` are scanned. That is O(n · d) time, where `d` is the number of divisors of `n`, and O(1) extra space.

That is fast enough for 10,000 letters. But each scan starts again from the first letter and forgets what the last one learned.

## Longest border gives the period

We don't need every row that agrees. We need only the first one: the shortest move that makes the string agree with itself.

Look at what that row holds. The letters under the string start the string, and they also reach its end. A piece like that, shorter than the whole string, is called a border. The shortest move leaves the longest border, so `move = n - border`. The move is also called the period.

One walk along the string finds it. `border[i]` is the longest border of the first `i + 1` letters, and `k` is the number of letters matched so far. If the next letter agrees, `k` grows by one. If it differs, the matched letters are not wasted: they are the start of the string itself. So `border[k - 1]`, already filled in, says how many of them can be kept. It holds the longest such piece, so no copy that could agree is skipped.

In the picture below, watch position 6. Three letters matched, and the next one differs. The orange entry says one can be kept, so the walk jumps two rows down.

<figure data-figure="one-walk"></figure>

The last border is 5, so the shortest move is 10 − 5 = 5. It divides 10, so the string is a repeat. This table is called the prefix function, or the failure function. It comes from the Knuth-Morris-Pratt search, KMP for short.

### The move must divide the length

A copy that agrees is not enough. On `abcab` the shortest move is 3, and 3 doesn't divide 5.

<figure data-figure="cut-short"></figure>

A border of 0 also means false. Then the move is `n` itself, which is one block, not two. The single letter `a` is the smallest such case.

### Why one move is enough

Could a longer move `q` divide the length when the shortest move `p` doesn't? No. Suppose blocks of `q` letters fill the string at least twice. Then going forward `q` places and back `p` lands on the same letter. There is always room, because both are at most half the string. So the string also agrees with itself moved by `q - p`.

Keep taking differences this way, and you reach the greatest common divisor of `p` and `q`. No move is shorter than `p`, so that divisor is `p`. Then `p` divides `q`, and so it divides the length too.

### A shorter way to write it

Write the string twice in a row, drop the first and last letters, and search for the string in what is left. It is found exactly when the answer is true. Dropping the two letters matters, because the doubled string always contains the two copies you wrote. Without it, `abcdabce` looks like a repeat. The cost depends on how your language searches, so be ready to explain the walk.

### Cost

Each letter raises `k` by at most one, and each fall lowers it by at least one. So there are never more falls than letters, and the walk takes O(n) time. The table takes O(n) space.
