## Try every word at the front

A word that fits at the front can leave letters that no word covers.

The tempting idea: take the longest word that fits, move past it, repeat. The picture below runs it on `abcd` with the words `ab`, `abc` and `cd`. Watch the last letter.

<figure data-figure="longest"></figure>

Taking `abc` strands the `d`, and the walk never goes back. No rule for picking one word is safe, so we try them all.

Whatever the first piece, what is left is the same question on fewer letters. So `can_split(start)` asks whether the letters from `start` to the end can be cut into words. It tries each word that fits at `start`, and asks again past it. When nothing is left, the cut is finished: true.

The picture below runs it on `aaaab` with the words `a`, `aa` and `aaab`. Watch the tints: the call from 3 comes up twice, in blue, and the call from 4 three times, in grey. Each time, all its work is done again.

<figure data-figure="calls"></figure>

It is right: every word that fits is tried at every start. But nothing is kept. A run of a's ending in b has no cut, so the search tries every way to cut the a's, up to 2^n of them for `n` letters. Each call compares up to `m` words, the size of the list, of up to `L` letters, the longest word. That is O(2^n * m * L) time in the worst case, and O(n) space for the calls waiting on each other.

## Remember each start position

Whether the letters from a start can be cut never depends on how the search got there, so it needs working out once.

Keep each answer in a box for its start, in `known`. A call whose start has a box returns its answer at once. Otherwise it works it out and writes it down. False answers must be kept too: the plain search redoes those most.

Below, on the same example, each orange call reads its box and has nothing under it.

<figure data-figure="memo"></figure>

A recursion that remembers its answers is called memoization. Each of the `n` starts is worked out once, trying `m` words of up to `L` letters. That is O(n * m * L) time, and O(n) space for the boxes and the calls.

## Mark the prefixes that can be cut

Looking at the last piece instead drops the recursion. A prefix is the first few letters of the string. Every cut of a prefix ends with a word. Take it away, and what is left is a cut of a shorter prefix.

So let `can[i]` say whether the first `i` letters can be cut. `can[0]` is true: no letters need no cut. For each `end`, try each last piece `s[start:end]`, shortest first. If it is a word and `can[start]` is true, `can[end]` is true. No piece longer than `longest`, the longest word, is tried. The words sit in a set, so each check is quick.

The picture below fills the boxes for `pineapple`. Watch the arrows: box 4 is true through `pine`, and box 9 through `apple` after it.

<figure data-figure="table"></figure>

This is dynamic programming: each box is built from boxes already final.

### Why it's correct

When the loop reaches `end`, every box before it is final. Every cut of the first `end` letters has a last piece of at most `longest` letters, and the loop tries each one. So `can[end]` is true exactly when a cut exists.

Without `can[0]` set to true, no box ever becomes true. And a word may be used again: `abab` with only `ab` is true.

### Cost

Each of the `n` boxes tries up to `L` pieces, and cutting and hashing a piece reads up to `L` letters. Building the set reads all `W` letters of the list. So the time is O(n * L^2 + W), and the space O(n + W).
