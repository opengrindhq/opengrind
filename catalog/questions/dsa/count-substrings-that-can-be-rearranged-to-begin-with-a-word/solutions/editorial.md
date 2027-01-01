## Check every substring

There are far too many ways to rearrange a substring to try them. But we never have to. Any order is allowed, so only the number of copies of each letter matters.

A substring is valid when it holds at least as many copies of every letter as `word2` does. The letters of `word2` go first, and the rest go at the end.

So fix a start and move the end one letter at a time. `need` holds how many copies of each letter `word2` has. `have` holds how many we have read. `missing` starts at the length of `word2`, and says how many letters we still owe. A letter lowers `missing` only when `have` is below `need` for it. Each time `missing` is 0, count one substring.

The picture below runs this on `word1 = "cbabab"` and `word2 = "abb"`. The grid has a cell for every substring: its row is the start, its column the end.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the count is right. But each start reads the rest of `word1` again. With `n` letters that is O(n²) time, plus `m` steps to count the letters of `word2`. A million letters make about 500 billion substrings. The two counts have 26 slots each, so it is O(1) space.

Two things in the grid show the waste. Once a row turns green, it stays green to its end. And the first green cell never moves left from one row to the next.

## Slide one window and count the ends that work

We only need one thing from each row: the first end that works. Call it `first`.

Reading one more letter never takes a letter away. So every end from `first` to the last position works too. That is `n - first` substrings, added in one sum.

The insight: `first` never moves left. If a substring was too short to be valid, cutting its start off can't make it valid. So the next start can carry on from where the last one stopped.

Keep a window, the run of letters from `left` up to the furthest letter read. Then, for each `left`:

1. While `missing` is above 0, take in the next letter, if there is one.
2. If `missing` is 0, the window ends at `first`. Add `n - first`.
3. Let the letter at `left` go. If `have` falls below `need` for it, raise `missing` by one.

In the picture below, each step settles a whole row. Watch the purple cell, the first end that works: it only stays or moves right.

<figure data-figure="moving-window"></figure>

The rows add 3, 3, 1 and 1, which makes 8. Look at what each leaving letter does. The c was never needed, so nothing changes. The first b was needed, so the window must read on to the next b. The a that leaves from position 2 is spare, because the window holds another.

This is the sliding window technique. In the code, `right` is the next position to read, so the window's last letter is at `right - 1`.

### Why nothing is missed

Every substring has one start, so it sits in exactly one row. In that row, the ends before `first` miss a letter, and the ends from `first` on miss none. So each valid substring is counted once, and no other is counted.

### Two traps

- **Checking only which letters are present.** `word2` can need two of a letter. On `word1 = "ab"` and `word2 = "aa"`, that mistake gives 2, but the answer is 0.
- **Lowering `missing` for every letter.** A letter that `word2` doesn't need pays for nothing, and neither does an extra copy. On `word1 = "a"` and `word2 = "b"`, that mistake gives 1, but the answer is 0.

### Cost

Each letter of `word1` enters the window once and leaves once. Each move changes one count and perhaps `missing`. Counting the letters of `word2` reads it once. So the time is O(n + m). The counts have 26 slots each, whatever the lengths, so it is O(1) space.
