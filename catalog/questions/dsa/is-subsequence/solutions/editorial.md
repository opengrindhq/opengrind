## Build a table of shared letters

The letters of `s` can sit anywhere in `t`, with others in between. When a letter appears twice in `t`, it is not obvious which one to use.

The careful way is to try both sides of every choice. Ask a wider question: how many letters can `s` and `t` share, in order? This is their longest common subsequence. If the answer is the length of `s`, all of `s` is in `t`.

Answer it for every beginning of `s` and every beginning of `t`, shortest first. When the two last letters are the same, pair them and add one. When they differ, leave one out and keep the larger answer.

The picture below fills the table for the fourth example, `s = "ab"` and `t = "baabc"`. Watch the last cell: it is 2, the length of `s`.

<figure data-figure="table"></figure>

Write `n` for the length of `s` and `m` for the length of `t`. The table has about `n` × `m` cells, so it takes O(n · m) time and space. That is about a million cells at most, which runs in time. But it counts shared letters for every pair of beginnings, and we only need a yes or no.

## Cut t after each match

The letters of `s` must be found in order. So look for the first one, then look for the second only in the part of `t` after it.

If a letter appears more than once, take the first one. It leaves the most of `t` for the letters still to come. The picture below does this on the first example.

<figure data-figure="cut"></figure>

If a letter is not in the rest, the answer is `false`. On `s = "map"` and `t = "pam"`, the `m` is found at the very end. Nothing is left to look for `a` in.

The searches together read `t` at most once. The cuts are the slow part. Each one can copy almost all of `t`, and there can be `n` of them. That is O(n · m) time, and O(m) space for the copy.

## Walk t once

We never look at the part that was cut off, so there is no need to cut. Remembering how far we are in each string is enough.

Read `t` from left to right. Keep `i`, the number of letters of `s` found so far, so `s[i]` is the letter needed next. When the letter of `t` is the one needed, take it and add 1 to `i`. Otherwise pass over it. One position in each string, both moving only forward, is called two pointers.

The picture below runs this on the fourth example. The grid has a cell for each letter of `s` with each letter of `t`, the same pairs the table worked through. Watch how few are compared: at most one in each column.

<figure data-figure="walk"></figure>

At the end, `s` fits if `i` has reached its length.

### Why the first match is safe

Suppose `s` fits in `t` some other way, using a later copy of a letter. Move that letter back to its first match. It still comes before the next letter, because it only moved left. So if any way works, taking each letter at the first chance works too.

### The traps

Counting letters ignores their order. On `s = "ca"` and `t = "abc"`, both letters are there, but no `a` comes after the `c`. The picture below shows the walk on the second example, where counting fails in the same way. The first letter needed is the last one in `t`.

<figure data-figure="walk-fails"></figure>

Comparing the strings place by place misses gaps. On `s = "bd"` and `t = "abcd"` it says `false`, but deleting `a` and `c` leaves `bd`.

Check that `i` is still inside `s` before reading `s[i]`. Once all of `s` is found, there is no letter left to compare.

### Cost

Each letter of `t` is read once, with one comparison at most. That is O(m) time. Only two positions are stored, so it is O(1) space.
