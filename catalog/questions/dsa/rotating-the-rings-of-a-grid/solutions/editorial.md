## Turn the whole grid k times

One turn is easy: every value takes the next cell around its ring. The hard part is that `k` can be a billion, and the rings have different lengths.

Start with one turn anyway. List a ring's cells clockwise from its top-left corner, and copy their values in that order. A counter-clockwise turn brings each cell the value that was one place ahead in this list. The last cell takes the value of the first. Do this for every ring, then repeat it all `k` times.

The picture below turns the second example five times. It also writes each ring as a line, read clockwise. Watch the tinted 3 move toward the front of its line, and compare the inner ring with the way it was given.

<figure data-figure="turns"></figure>

This is correct, because it does exactly what the question says. But each turn rewrites all `m × n` cells, so it takes O(k · m · n) time. A 50 by 50 grid and a billion turns make 2.5 trillion writes. The result grid takes O(m · n) space.

The fourth turn shows the waste. The inner ring has four cells, so four turns brought every value home, and the fifth only repeated the first.

## Shift each ring by k modulo its length

A ring with `size` cells reads the same again after `size` turns. So full trips change nothing, and only the remainder `shift = k mod size` counts. Rings differ in length, so each one has its own `shift`.

First we need the ring's cells in order. The picture below lists each ring of the second example, one side at a time, and then works out its shift. Watch the corners: each side takes its first corner and leaves its last one to the next side.

<figure data-figure="list-ring"></figure>

One turn brings a cell the value one place ahead. So `shift` turns bring it the value `shift` places ahead. Place `i` of the list takes the value from place `(i + shift) mod size`, and the `mod` wraps past the end back to the front.

The picture below does this on the first example, where one ring of eight cells turns eleven times. Watch the lower line: it is the upper line, slid three places toward the front.

<figure data-figure="slide"></figure>

Sliding a list like this, with the front coming back at the end, is called a cyclic shift.

### Why it is correct

The list holds each cell of a ring once, in clockwise order. The values move the other way, so one turn is one place toward the front, and `k` turns are `k` places. Dropping full trips changes nothing. Values never leave their ring, so the rings can be handled one by one.

The code reads from `grid` and writes to `result`. No write can destroy a value that is still needed.

### The traps

The sign decides the direction. With `i - shift` the rings turn clockwise. On the 2 by 2 grid `[[4, 6], [2, 9]]` with one turn, that gives `[[2, 4], [9, 6]]` instead of `[[6, 9], [4, 2]]`.

The length must be right too. A border of `m` rows and `n` columns has `2 × (m + n) - 4` cells, because each corner is shared by two sides. Taking the length of the list avoids the sum.

### Cost

Every cell is listed, copied and written once, so this takes O(m · n) time, whatever `k` is. The result grid takes O(m · n) space. The lists hold one ring at a time, which is less.
