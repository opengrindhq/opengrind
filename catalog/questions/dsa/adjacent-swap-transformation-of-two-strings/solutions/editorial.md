## Left to right by swaps

The hard part is that a swap moves two letters. Mending one position can spoil another, so the order you work in matters.

First, can it be done at all? A swap never adds or removes a letter. So both strings must hold the same letters, each the same number of times. If they don't, return an empty list. Sorting both strings and comparing them checks this, and it catches different lengths too.

The simplest search tries everything. From `source`, make every string one swap away, then every string one swap from those, until `target` turns up. That works, but there may be far too many strings. Ten different letters have 3,628,800 orders, and the strings here can have 50 letters.

There is no need to try every string. Keep a copy of `source`, called `s`, and work through the target from left to right. For each position, find the letter it needs in `s`: the first one at that position or after it. Then swap that letter left, one place at a time, and record the string after every swap.

The picture below does this for `abc` and `bca`. Watch the green boxes: once a position matches, no later swap touches it.

<figure data-figure="walk"></figure>

There, no position needed more than one swap. A letter further away needs one swap for every place it moves, and every string on the way goes in the list.

<figure data-figure="travel"></figure>

### Why it's correct

The needed letter is always there to find. Both strings hold the same letters, and the fixed positions have used the same ones from each. So the letters left in `s` are exactly the ones the target still needs.

A swap never breaks a fixed position either. The letter starts at position `i` or later and stops at `i`. So every swap stays at `i` or to its right. When the last position is fixed, `s` equals the target.

Every swap also makes a new string. We take the first copy of the letter, so the letters it passes are all different from it.

This also covers the small cases. If the strings already match, nothing moves and the list holds only `source`. Two empty strings give a list with one empty string.

### The trap: a letter that comes twice

The search must begin at the position being fixed. In the next picture, `abb` has to become `bba`, so the letter b is needed twice.

<figure data-figure="repeats"></figure>

If every search begins at position 0 instead, it can stop at a letter that is already fixed. The picture below runs that mistake on the same two strings.

<figure data-figure="from-start"></figure>

The test `search-from-start-trap` catches it. Strings with no repeated letter never show this bug.

### Cost

With n letters, the first may move `n - 1` places, the next `n - 2`, and so on. That is at most `n(n - 1) / 2` swaps, or 1,225 for 50 letters. Each swap records a string of n letters. So the time is O(n³), and almost all of it goes on writing the answer. The list also takes O(n³) space. Beside it, the code keeps only `s` and the two sorted copies.

Compared with the search, we never build a string that isn't in the answer.
