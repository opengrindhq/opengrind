## Rotate and compare

After `n` rotations the string is always back. The hard part is knowing whether it came back sooner, and when.

The simplest way is to try. Rotate by 1, then 2, then 3, and compare each result with `s`. There is no need to build the rotated string: after `turns` rotations, position `i` holds `s[(i + turns) % n]`.

The picture below runs this on `abaababaab`. The orange letters are the ones that went round to the end.

<figure data-figure="every-rotation"></figure>

This is correct, because no smaller number of rotations is skipped. Most rows fail within a few letters. But take 9,999 `a`s and one `b`. Every row now agrees until its `b` turns up, so 10,000 letters take about 50 million comparisons. That is O(n²) time and O(1) extra space.

## Shortest block with the prefix function

Look at one row before its orange letters. Call that part the front. After `turns` rotations, the front is the last `n - turns` letters of `s`, lying under the first `n - turns` letters of `s`.

So if the front agrees, one piece both starts and ends `s`. A piece like that, shorter than the whole string, is called a border. The first front that agrees belongs to the longest border, which gives `turns = n - border`.

One walk along the string finds the longest border. `border[i]` is the longest border of the first `i + 1` letters, and `same` is how many letters agree so far. If the next letter agrees, `same` grows by one.

If it differs, that row is finished, but its green letters are not wasted. They are the start of `s` itself, so their own longest border is already known: it is `border[same - 1]`. That many letters can be kept without reading them again. If the letter differs there too, fall again.

A fall can jump over rows, and none of them could have worked. A row in between would need more of the green letters to start `s` again, and `border` already holds the most that do.

In the picture below, watch position 6. Three letters agreed, and the next one differs. The blue entry says one can be kept, so the walk jumps over the fourth rotation.

<figure data-figure="one-walk"></figure>

This list is called the prefix function, or the failure function. It comes from the Knuth-Morris-Pratt search, KMP for short.

### The orange letters

The front says that every letter equals the one `turns` places before it. So the first `turns` letters are a block, and it repeats to the end of `s`.

If `turns` divides `n`, the string is whole blocks. Rotating by one block puts a block on every block, and the orange letters agree too. A smaller number can't work, because its front is already ruled out.

If `turns` doesn't divide `n`, the last block is cut short. The picture below skips this check, on `abcabcab`.

<figure data-figure="cut-block"></figure>

### Why the answer is then n

Could some larger number `k`, still below `n`, work? No. Let `p` be the shortest move, `n - border`.

- If `k` rotations restore `s`, so do two times `k`, three times `k`, and so on round the string. One of these lands on the greatest common divisor of `k` and `n`. Call it `g`. It divides `n`, so `s` is at least two whole blocks of `g` letters.
- The front agrees for `g` too, so `p` is at most `g`. Take any letter of the first block. The letter `p` places on is still inside the first two blocks, so the two are equal. All the blocks are the same, so this holds for every letter, round the end too. So `p` rotations restore `s`.
- Now use the first step on `p`. The greatest common divisor of `p` and `n` works as well. Nothing below `p` works, so that divisor is `p` itself, and `p` divides `n`.

So when `p` doesn't divide `n`, only `n` rotations restore the string. In `abcabcab`, `p` is 3 and `n` is 8, so 4, 5, 6 and 7 can't work either.

### Cost

Each letter raises `same` by at most one, and each fall lowers it by at least one. So there are never more falls than letters, and the walk takes O(n) time. The list takes O(n) space.
