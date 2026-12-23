## Grow each piece until it closes

A cut looks fine until a letter you already passed turns up again. You can't tell from the letters behind you. You have to know what is still ahead.

The direct way is to ask, for one piece at a time. Start a piece at the first letter left. Search the string for that letter's last copy, and stretch the piece to reach it. The stretch takes in new letters, so do the same for each of them. When every letter in the piece has been checked, cut, and start the next piece after it.

The picture below walks `abacdcd`. The grid under the string has a row for each search. It tints every position the search read, from the right end back to the last copy.

<figure data-figure="grow"></figure>

This is correct. The piece stretches only when it must, and it is cut only when all its letters are inside.

The cost is in the grid. Each of the `n` letters starts its own search, and one search can read up to `n` positions. That is O(n²) time: up to 250,000 reads for 500 letters. It keeps only a few numbers besides the answer, so the space is O(1).

## Last position of each letter, one sweep

The searches keep asking the same question: where is the last copy of this letter? The answer never changes, so work it out once for every letter.

The picture below shows why the last copy is all we need. Each letter ties together the stretch from its first copy to its last.

<figure data-figure="spans"></figure>

A piece can end at a position only when no letter up to there has a copy further right.

So walk the string once to record each letter's last position. Then walk it again and keep `reach`, the furthest last position of any letter passed. When the walk stands on `reach`, cut there. Taking the best step at each point and never going back is called a greedy method.

The picture below runs this on the same string. Watch position 1: `b` never comes back, but the piece is still open, because `a` does. Then watch position 4, where `d` pushes `reach` past the last `c`.

<figure data-figure="sweep"></figure>

### Why these are the most pieces

Each box under the string is a place for a cut. While `i` is before `reach`, a letter already passed has its last copy at `reach`. A cut there would split that letter, so no valid answer has one. The walk makes every other cut, so no answer can have more.

### Two near misses

- **Looking only at the first letter of a piece.** On `abcbac`, the first `a` reaches position 4, but the `c` inside reaches 5. Cutting after the last `a` splits the `c`. The answer is one piece of 6.
- **Cutting after any letter that never comes back.** On `aba`, the `b` is finished at position 1, but the `a` isn't. The answer is one piece of 3.

Both forget that the piece must reach the furthest last copy of all its letters.

### Cost

One walk fills the table and one walk makes the cuts, so the time is O(n). The table has at most 26 entries, one for each letter, so the space is O(1) besides the answer.
