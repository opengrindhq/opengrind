## Recursive split check, no memory

A word may be cut in many places, and one bad early cut can hide a good one.

The tempting idea is to cut off the longest listed word again and again. With `ab`, `abc`, `cd` and `abcd`, it takes `abc` from `abcd` and gets stuck on `d`. But `ab` then `cd` works. So we try every first piece.

After any first piece, what is left is the same question on fewer letters. So `can_build(rest, whole)` tries each listed word at the front of `rest`, then asks again about what follows. When nothing is left, the cut is finished: true. The piece may never be `whole`, the word being checked.

The picture below runs it on `aaab`, `a` and `aa`. Watch the blue and grey boxes: the same letters left, asked more than once.

<figure data-figure="splits"></figure>

It is right, because no first piece is skipped. But nothing is kept. When 29 `a`s are followed by a `b` and every shorter run of `a`s is listed, the search tries every way to cut the `a`s.

Let `L` be the length of the longest word, at most 30, and `N` the letters in the whole list. The time is O(2^L) for one word in the worst case. The space is O(N) for the set of words, and O(L²) for the leftovers of the calls waiting on each other.

## Dynamic programming over every substring

Whether the first few letters can be cut never depends on what comes after them, so one box can keep each answer.

Let `reach[i]` say whether the first `i` letters can be cut. `reach[0]` is true: no letters need no cut. To fill box `end`, look for a last piece `w[start:end]` that is a listed word, with `reach[start]` true before it. This is dynamic programming: each box is built from boxes already final.

Which words may be pieces? Every piece of a built word is shorter than it. So sort the words by length, and keep a set of those already checked. A word joins the set after its own check, so it can never be its own piece.

The picture below runs it on the list that beat the longest-first idea. Watch `abcd`: box 3 is true through `abc`, but box 4 comes from box 2 through `cd`.

<figure data-figure="boxes"></figure>

Each word has about L²/2 pieces, and cutting and looking up a piece reads up to `L` letters. That is O(L³) for one word, and O(N × L²) for the whole list. Sorting costs less than that. The set takes O(N) space.

## Prefix tree, walk forward from each reachable position

Pieces that start at the same place begin with the same letters, so looking up each one alone reads those letters again and again.

Store the checked words in a prefix tree, also called a trie: one letter on each node, and a mark where a word ends. Then a single walk down the tree reads the letters from `start` and meets every piece that begins there. When the next letter has no branch, no longer piece can match, so the walk stops.

So turn the filling round. From each true box, walk forward. Each time a word ends, the box after that letter becomes true.

The picture below runs it on the same words. Watch how far each walk gets, and which boxes are skipped.

<figure data-figure="walk"></figure>

### Why nothing is missed

Boxes are taken from left to right, and a walk only changes boxes ahead of it. So when we reach a box, it is final. Every cut is a chain of pieces, and each piece starts at a true box, whose walk finds it. A box that is false starts no piece, so skipping it loses nothing.

The order of the last step matters. If `zz` went into the tree before its check, it would find itself and count as built.

### Cost

Each letter of a word starts at most one walk, of at most `L` letters. So the time is O(N × L), with `L` at most 30. The tree has at most one node for each letter in the list, so the space is O(N).
