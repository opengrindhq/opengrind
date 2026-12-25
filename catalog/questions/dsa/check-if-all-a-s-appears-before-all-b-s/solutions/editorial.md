## Check every pair of letters

One misplaced letter anywhere breaks the order, and it can hide in the middle of the word. So the question is how much of the word each letter must be compared with.

The rule is about pairs: no `b` may come before an `a`. The direct way is to check every pair of an earlier letter and a later letter. If the earlier one is `b` and the later one is `a`, the word is out of order.

The picture below checks `abbab` this way. Watch the grid: each step settles one pair.

<figure data-figure="every-pair"></figure>

This is correct, because it is the rule itself. One pair out of order is enough to answer `false`. To answer `true`, every pair must be checked.

A word of 100 letters has 4,950 pairs. That is fast enough here, but the work grows with the square of the length: O(n²) time. It stores two positions, so the space is O(1).

## Flag the first b, then fail on any later a

The pairs ask the same thing again and again. For an `a`, each pair asks about one letter in front of it: is this one a `b`? But it doesn't matter which letter is the `b`, or how many there are. **An `a` is out of order when any `b` is in front of it.**

So one fact is enough: has a `b` been read yet? Keep it in a flag, a variable that is either true or false. Then read the word once, from left to right:

- A `b` sets the flag.
- An `a` with the flag set means the answer is `false`.
- An `a` with the flag not set is fine, so read on.

The picture below runs this on the same word. Watch the grid again: each letter now settles its whole column.

<figure data-figure="one-flag"></figure>

The code stops at the first out-of-order `a`. When there is none, it reads the whole word, as the next picture shows on `aabbb`.

<figure data-figure="in-order-word"></figure>

Five letters settled all ten pairs, and the answer is `true`.

### Why it's correct

Every pair has one later letter. If that letter is a `b`, the pair is in order. If it is an `a`, the flag says whether any earlier letter is a `b`. So no pair is missed.

The flag is never unset, because a later letter can't move a `b` that was already read.

A word with only one kind of letter needs no special case. With no `b`, the flag is never set. With no `a`, nothing ever checks it. Both give `true`.

### Two shortcuts that fail

**Checking only the two ends.** The word `abbab` starts with `a` and ends with `b`, so this says `true`. But the `a` at position 3 comes after two `b`s. This check also rejects a word of only `b`s, which is in order.

**Comparing the number of `a`s with the position of the first `b`.** In a word in order, such as `aabbb`, both are 2. But in `aaaaaaaa` there is no `b` to find, and the search returns -1. The count is 8, so the check says `false` for a word that is in order.

### Cost

Each letter is read at most once, with constant work, so the time is O(n). In a word in order, any two unread letters could be a `b` and then an `a`. So all but one letter must be read, and no method beats O(n) in the worst case. The flag is the only thing stored, so the space is O(1).
