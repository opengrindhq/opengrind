## One pass, in place

Each swap is easy. The care goes into the end of the list, where the last element may or may not have a partner.

### Start with a second list

The direct way builds a new list. For each pair, write the second element, then the first. Copy a lone last element as it is. Then copy everything back, because the question asks for `arr` itself to change.

For `n` elements that takes O(n) time. It also takes O(n) space, for a second list as long as the first.

### Why the second list isn't needed

Positions 0 and 1 only trade with each other. So do 2 and 3. No position belongs to two pairs, so a swap never spoils an element that another pair needs. Each pair can be swapped right where it is.

This is no faster, since every pair must still be visited. What it saves is the second list.

Let `i` be the first position of a pair, so its partner is at `i + 1`. Start `i` at 0 and move it two positions on after each swap. Let `stop` be the last position, `n - 1`. A pair can start only before `stop`, because only then is there a partner.

Watch the last element in the picture below. It never moves, and the loop needs no special case for it.

<figure data-figure="swap"></figure>

### Why it is correct

`i` stands at 0, 2, 4 and so on, which are exactly the positions where a pair can start. Each one before `stop` has a partner, so every full pair is swapped once. Nothing touches that pair again.

With an odd length, `i` would land on `stop` itself, so the last element is left alone. With an even length, `i` would jump past `stop`, and no element is left over. An empty list or a single element has no pair, so the loop never runs.

### Where it goes wrong

Put `stop` one position too early and an odd length still works. An even length loses its last pair. The picture below runs the right loop on `3, 1, 4, 1` and marks the early stop beside the right one.

<figure data-figure="even"></figure>

Put `stop` one position too late, at `n`, and an odd length breaks instead. The last element looks for a partner outside the list. In Python and Java that is an error.

Moving `i` by one instead of two swaps pairs that share a position. The first element is then carried all the way to the end: `1, 2, 3, 4, 5` becomes `2, 3, 4, 5, 1`.

In C++, `arr.size() - 1` is a trap on an empty list. The size is unsigned, so 0 minus 1 becomes a huge number. Turn the size into an `int` first, as the code does.

### Cost

There are `n // 2` swaps, and each takes constant work, so the time is O(n). Only `i`, `stop` and the elements held during a swap are stored, so the extra space is O(1).
