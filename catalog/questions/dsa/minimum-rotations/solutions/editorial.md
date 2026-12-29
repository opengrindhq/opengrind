## Rotate and compare

After `n` rotations the string is always back. The hard part is knowing whether it came back sooner, and when.

The simplest way is to try. Rotate by 1, then 2, then 3, and compare each result with `s`. There is no need to build the rotated string: after `turns` rotations, position `i` holds `s[(i + turns) % n]`.

The picture below runs this on `aabaaaba`. The orange letters are the ones that went round to the end.

<figure data-figure="every-rotation"></figure>

This is correct, because no smaller number of rotations is skipped. Most rows fail within a few letters. But take 9,999 `a`s and one `b`. Every row now agrees until its `b` turns up, so 10,000 letters take about 50 million comparisons. That is O(n²) time and O(1) extra space.

## Shortest block with the prefix function

Look at one row before its orange letters. Call that part the front. After `turns` rotations, the front is the last `n - turns` letters of `s`, lying under the first `n - turns` letters of `s`.

So if the front agrees, one piece both starts and ends `s`. A piece like that, shorter than the whole string, is called a border. The first front that agrees belongs to the longest border, which gives `turns = n - border`.

One walk along the string finds the longest border. `border[i]` is the longest border of the first `i + 1` letters, and `same` is how many letters agree so far. If the next letter agrees, `same` grows by one.

If it differs, that row is finished, but its green letters are not wasted. They are the start of `s` itself, so their own longest border is already known: it is `border[same - 1]`. That many letters can be kept without reading them again. If the letter differs there too, fall again.

In the picture below, watch position 5. Two letters agreed, and the next one differs. The blue entry says one can be kept.

<figure data-figure="one-walk"></figure>

This list is called the prefix function, or the failure function. It comes from the Knuth-Morris-Pratt search, KMP for short.

### The orange letters

The front says that every letter equals the one `turns` places before it. So the first `turns` letters are a block, and it repeats to the end of `s`.

If `turns` divides `n`, the string is whole blocks. Rotating by one block puts a block on every block, and the orange letters agree too. A smaller number can't work, because its front already failed.

If `turns` doesn't divide `n`, the last block is cut short. The picture below skips this check, on `abcabcab`.

<figure data-figure="cut-block"></figure>

### Why the answer is then n

Could some larger number `k`, still below `n`, work? No. Let `p` be the shortest move, `n - border`.

- If `k` rotations restore `s`, so do two times `k`, three times `k`, and so on round the string. So the greatest common divisor `g` of `k` and `n` works too. It divides `n`, so blocks of `g` letters fill `s` at least twice.
- Its front agrees, so `p` is at most `g`. Going `g` places forward and `p` back lands on the same letter, so `s` also agrees with itself moved by `g - p`.
- Keep taking differences, and you reach the greatest common divisor of `p` and `g`. No move is shorter than `p`, so that divisor is `p`. Then `p` divides `g`, and so it divides `n`.

So when `p` doesn't divide `n`, only `n` rotations restore the string.

### Cost

Each letter raises `same` by at most one, and each fall lowers it by at least one. So there are never more falls than letters, and the walk takes O(n) time. The list takes O(n) space.
