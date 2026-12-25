## Add up every run

Each entry is a plain total. What needs care is where its numbers sit: after the position or before it, and sometimes past the end of the list.

Call the numbers that go into one entry its run. A positive key puts the run just after the position. A negative key puts it just before.

The list is a circle, so a run that passes the last position carries on at the first. In code, the remainder does this: position `p` past the end is `p % n`.

The simplest method takes each position and adds up its run. The picture below does this for `code = [2, 8, 6, 1, 5]` and `k = 2`. Watch the last two rows, where the run wraps.

<figure data-figure="every-run"></figure>

It is correct, because it does exactly what the statement says. A zero key has an empty run, so every total is 0. Each of the `n` positions costs `|k|` additions, so the time is O(n × |k|). Here that is at most 100 × 99 = 9,900 additions, which is fast enough. The space is O(n), all of it for the new list.

## One pass round the circle

Every number was read `|k|` times. Compare two rows of that grid, one above the other. The lower run starts one position later and ends one position later. **So the new total is the old total, plus the number that joins, minus the number that leaves.**

Add up the first run in full, then make this change once for each later position. The picture below uses the same list. After the first row, each row gets just one orange number.

<figure data-figure="slide"></figure>

A run of fixed length that moves along like this is called a sliding window.

With `k = 2` it saves nothing: one addition and one subtraction replace two additions. With `k = 99`, those same two operations replace 99.

### A negative key

Only the start changes. The run for position 0 is now the last `|k|` numbers, so it starts at `n + k`. From there the code is the same.

<figure data-figure="slide-back"></figure>

### Why no total is wrong

The first total is added up in full. Each move makes the only two changes between one run and the next, so a right total gives a right total. Every position gets one.

A zero key returns zeros at once, since there is no run to move.

### Two traps

**Stopping at the end of the list.** With `[1, 2, 3, 4]` and `k = 3`, only position 0 has its whole run before the end.

<figure data-figure="no-wrap-run"></figure>

**Ignoring the sign.** With `[1, 2, 3, 4, 5, 6]` and `k = -2`, position 0 needs 6 + 5 = 11. Code that uses only the size of the key adds 2 + 3. Two positions still come out right, by luck.

<figure data-figure="sign-ignored"></figure>

### Cost

The first run takes at most `n - 1` additions. Each position then takes one addition and one subtraction. That is O(n) time, whatever the key is. The new list takes O(n) space, and the rest is a few numbers.
