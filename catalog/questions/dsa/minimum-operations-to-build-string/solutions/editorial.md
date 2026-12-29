## Compare the halves at every length

An append adds one letter and a doubling can add thousands. But a doubling only helps when the string really repeats, and doubling too early can skip a better one.

Start with what can't happen. Moves only add letters at the end, and nothing is ever removed. So every string on the way is the front of `s`, also called a **prefix**. Only its length changes.

That leaves one number to find for each length: the fewest moves that build it. Now look at the last move into a length.

- **An append.** It came from the length just before.
- **A doubling.** It came from half the length. This works only when the second half is a copy of the first.

Take the smaller of the two and add one move. Working out each length from shorter ones like this is called dynamic programming.

The picture below fills one box per length for `aabaabc`. Watch length 6, where the doubling saves two moves.

<figure data-figure="last-move"></figure>

### Why not double whenever you can?

It is tempting to build from the left and double the moment it fits. The picture below does that on six equal letters.

<figure data-figure="too-early"></figure>

It jumps from two letters to four and never stops at three. The best way does. The boxes avoid this, because each length looks back at the best way to reach its own half.

### Cost

Comparing two halves can read half the string. On one letter repeated 100,000 times, no comparison stops early, and that is about 1.25 billion comparisons. The time is O(n²), and the boxes take O(n) space.

## Know every match length first

The boxes are cheap. The reading is not. At length 6 we asked whether the letters from position 3 repeat the first three. At a longer length we may read the same letters again.

So ask one question per position, once: how many letters, reading on from here, agree with the front of `s`? Call it the **match length**. The second half of a length starts at position `half`. The halves are equal exactly when the match length there is at least `half`.

### Every match length in one pass

Go from left to right, and keep the match that reaches furthest right. Call it the **box**. It is a copy of the front, so a position inside it has a **twin**: the same place in the front. The twin's match length is already known.

- **The twin's match ends inside the box.** The same letters agree here and the same letter differs. Copy the number.
- **The twin's match reaches the end of the box.** Only the letters inside the box are sure. Start from those and read on.
- **The position is past the box.** Nothing is known. Read from the front.

<figure data-figure="matches"></figure>

That string never needs the middle case. The next one, `aaab`, does. Watch position 2, where the twin's number is too large to copy.

<figure data-figure="box-end"></figure>

This list of match lengths is the **Z-array**, and the method that fills it is the **Z-function**.

Stopping at the end of the box matters. On `aaab`, copying the twin's 2 would claim that `aa` and `ab` are equal, and the answer would be 3 instead of 4.

### Fill the boxes again

Now each length needs one look. The picture below fills the same boxes, with the match lengths in the middle row.

<figure data-figure="one-look"></figure>

### Why it is right

Every way to build a length ends in one of two moves, and each length tries both. The lengths they come from are shorter, so their boxes are already final. The match length gives the same yes or no as reading both halves.

### Cost

In the first pass, each letter that agrees moves the end of the box right, and it never moves back. Each position also stops at one letter that differs, at most. So that pass makes at most about 2n comparisons. Filling the boxes takes constant work per length. The total is O(n) time, and the two lists take O(n) space.
