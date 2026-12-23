## Keep the survivors in a stack

One asteroid can meet many others, and each meeting changes who is next to whom.

The direct way is to play it out. Scan the row for a positive number with a negative one right after it, remove the loser, and scan again. Stop when no such pair is left.

That is correct, but a scan may remove only one asteroid. In a row like `[1, 1, 1, -5]`, the `-5` destroys the others one at a time. With `n` asteroids that can take `n` scans of up to `n` steps: O(n²) time. Most of each scan reads asteroids that haven't changed.

So bring the asteroids in one at a time, from the left, and keep the survivors so far. Where can a new asteroid meet anything?

Only at the right end. If it moves right, every survivor is on its left and can't catch it. If it moves left, it must get past the nearest survivor before it can reach the next.

So each asteroid follows these rules:

1. If it moves right, it joins the survivors.
2. If it moves left and the last survivor moves right, they meet. A smaller survivor is removed, and the new asteroid meets the next one.
3. If the two are the same size, both are gone.
4. If the survivor is bigger, only the new asteroid is gone.
5. If no survivor that moves right is left to meet, the new asteroid joins.

The picture below runs this on the fourth example. Watch the top of the survivors: every meeting happens there. When the `-3` beats the `1`, the `3` is on top again, ready for the next meeting.

<figure data-figure="survivors"></figure>

A list where you add and remove only at one end is called a stack, and that end is its top.

### Why nothing is missed

The survivors never hold a pair that could still meet. A left-mover joins only when no right-mover is left before it. So the survivors are always some left-movers, then some right-movers, and those move apart.

That is also why the loop can stop at a left-mover on top: everything under it moves left too.

The order of the meetings is safe as well. Two asteroids meet only when nothing is left between them, and the top is always the nearest.

### Two easy mistakes

**Stopping after one meeting.** An `if` in place of the `while` lets each asteroid meet only one survivor. The picture below runs that on `[9, 3, 2, -5]`. The last step leaves two asteroids that still face each other.

<figure data-figure="one-meeting"></figure>

**Letting a tie spare the new asteroid.** On `[6, -6, -2]`, the `6` and the `-6` destroy each other, so the answer is `[-2]`. Code that only removes the `6` returns `[-6, -2]`.

### Cost

One left-mover may take part in many meetings. But every meeting destroys at least one asteroid, and a destroyed one never comes back. So there are fewer than `n` meetings in the whole run, and the time is O(n).

If nothing meets, every asteroid is kept, so the stack takes O(n) space.
