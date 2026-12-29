## Hand out moves one position at a time

Working out one position is easy. To turn `y` into `b`, shift it three times: `z`, `a`, `b`. The hard part is that each move works only once, and two positions may want the same one.

There is a way out. A shift of 26 goes once around the alphabet and changes nothing. So move 29 does the same as move 3, and so does move 55. The moves that give one shift are 26 apart.

So go through the positions in order. Work out the shift each one needs, from 1 to 25. Take the smallest free move that gives it. If that move is past `k`, the answer is false.

The picture below runs this on the fourth example. Each column holds the moves that give one shift. Move 26 has no column, since it changes nothing. Watch what happens when a column's first move is already taken.

<figure data-figure="hand-out"></figure>

This is correct. Taking the smallest free move leaves only larger ones, so we pass `k` only when every usable move in that column is gone.

But each position starts at the top of its column again. If 100,000 positions need the same shift, the last one steps past 99,999 taken moves. That is about 5 billion steps in all, so O(n²) time. Remembering the taken moves needs O(n) space.

## Count the positions for each shift, then check each against its moves

Positions that need the same shift can swap moves with each other. So it doesn't matter who gets which move. It only matters how many positions need each shift.

First count them. The picture below goes through the same example, with one count for each shift.

<figure data-figure="tally"></figure>

Then compare each count with the moves available. Shift `d` can use moves `d`, `d + 26`, `d + 52` and so on, up to `k`. When `k` is at least `d`, there are `(k - d) // 26 + 1` of them: the first move, plus one for each full 26 after it. When `k` is smaller than `d`, there are none.

In the next picture, watch the third column. Its next move, 29, is just out of reach.

<figure data-figure="compare"></figure>

With `k = 29` the third column would hold two moves, and the answer would be true.

### Why it's correct

A move gives only one shift, so it sits in only one column. Columns never compete, and each can be checked alone. If a count fits in its column, every position there gets its own move. If one count doesn't fit, some position has no move at all.

Two mistakes are common. The first is giving each shift a single move. On `s = "aa"`, `t = "bb"`, `k = 27`, that returns false, but moves 1 and 27 do the job.

The second is forgetting the wrap from `z` to `a`. From `b` to `a` the plain difference is −1. No move shifts backward, so the real shift is 25. Take the difference modulo 26 to get it. In C++, Java and JavaScript, add 26 before the last `%`, because `%` can return a negative number there.

### Cost

Counting looks at each position once, and the check looks at 25 shifts. That is O(n) time. There are always 26 counts, however long the strings are, so the extra space is O(1).
