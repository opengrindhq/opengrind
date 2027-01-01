## Write down every time, then look

The input says when each button was pressed, not how long the press took. A late press is not a long one.

A press takes the time since the press before it. So subtract the previous press's time from its own. The first press has nothing before it, so it counts from time 0.

The simplest way is to work out every time and write it in a list. Then find the longest time in the list. Several presses may share it, so go through the list once more. Take the smallest index among the buttons whose press took that long.

The picture below does this for six presses. Each stretch starts where the one before it ended, so its length is how long that press took.

<figure data-figure="every-time"></figure>

This is right, and it is already fast: a few walks over the presses, so O(n) time. But the list holds one number for every press, which is O(n) space. Most of those numbers are never needed again.

## One pass, keeping the best push

**A press that loses once can never win, because the press that beat it is still there.** So we don't need the list. We keep only the best press so far: its button and how long it took.

Measure each press as before, then compare it with the best:

- **Longer.** It becomes the best, whatever its index.
- **Equally long.** It becomes the best only if its index is smaller.
- **Shorter.** It is out, whatever its index.

To measure the next press we also need the time of this one. So we carry three numbers: the previous press's time, the best button and its time.

The picture below runs this on the same six presses. Watch the box beside the rows, and the two ties near the end.

<figure data-figure="keep-best"></figure>

The code starts the best time at -1. Every press takes at least 1 unit, so the first press always replaces it.

### Why it is correct

After each step, the box holds the answer for the presses read so far. The first press is the answer on its own. Each later press replaces the best or loses to it, by the same rule the question uses. After the last press, the box holds the answer for all of them.

### Four ways to get it wrong

**Forgetting the first press.** If the clock starts at the first press, that press is never measured. On `first-press-long` the first press takes 10 units and the second takes 1. The mistake returns 4, and the answer is 3.

**Keeping the first of a tie.** If only a longer press can take over, the earliest of the equal presses stays. On `example-2` this returns 8 instead of 5.

**Letting a smaller index win on its own.** The index only matters when two times are equal. Without that condition, `example-1` returns 2 instead of 4.

**Adding up the presses of one button.** Each press is measured on its own. On `example-4` button 7 is pressed twice, for 2 and 3 units. Its total of 5 is the largest, but no single press of it beats button 2.

### Cost

Each press takes one subtraction and at most three comparisons, so this is O(n) time. We can't skip a press, because it could be the longest. Only three numbers are kept, so the extra space is O(1).
