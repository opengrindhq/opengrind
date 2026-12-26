## Read str1 once

Any group of letters in `str1` can be bumped, so there seem to be far too many choices.

The simple way is to try every group. For each one, bump its letters and check whether `str2` is a subsequence. Each letter is either bumped or not, so every extra letter doubles the number of groups. At 20 letters there are over a million groups. At 100,000 letters it would never finish.

But we don't need to choose the bumps first. A letter of `str1` has only two versions: as it is, or bumped. We can decide when we reach it, because we know which letter of `str2` we need.

Read `str1` from left to right. Keep `j`, the number of letters of `str2` matched so far. Then `str2[j]` is the letter needed next. If either version of the current letter is the one needed, match it and add 1 to `j`. Otherwise pass over it.

The picture below runs this on `str1 = "xbz"` and `str2 = "ya"`. Watch the row of bumped letters, and what the `z` becomes.

<figure data-figure="walk"></figure>

If `j` reaches the length of `str2`, the answer is `true`. If `str1` ends first, it is `false`.

### Why the first match is safe

Sometimes two letters of `str1` can match the same letter of `str2`. It is tempting to wait for the one that needs no bump. But bumps cost nothing, and waiting uses up letters. The picture below tries both on `str1 = "mn"` and `str2 = "no"`.

<figure data-figure="wait-or-take"></figure>

Suppose some way of matching uses a later letter. Move that match back to the first letter that can match after the previous match. It still comes before the next match, so nothing else changes. So if any way works, taking every first match works too.

This is a greedy method: it takes the first choice that works and never goes back. With one position in each string, both moving only forward, it is also called two pointers.

### The traps

The order matters. On `str1 = "ab"` and `str2 = "zc"`, the `b` could become `c`, but nothing can match the `z` before it.

<figure data-figure="walk-fails"></figure>

Both versions of a letter must be compared. The picture below forgets the bump on `str1 = "mno"` and `str2 = "mp"`. It says `false`, but the answer is `true`.

<figure data-figure="no-bump"></figure>

A bump goes forward only. On `str1 = "c"` and `str2 = "b"` the answer is `false`. And a `z` must wrap: on `str1 = "yz"` and `str2 = "a"` the answer is `true`.

Stop once all of `str2` is matched. After that, `str2[j]` is past its end.

### Cost

Write `n` for the length of `str1`. Each letter is read at most once and compared at most twice. That is O(n) time. Only `j` and a few single values are stored, so it is O(1) space.
