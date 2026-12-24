## Try every side for every stick

The length of a side is easy: the total length divided by four. If that leaves a remainder, the answer is `false`.

The hard part is choosing which sticks go together. A stick may fit on several sides, and nothing says yet which one is right.

A rule of thumb is tempting: take the sticks longest first, and lay each one on the side that is shortest now. The picture below tries it on `[2, 2, 3, 3, 4, 7, 7]`, which does make a square. Watch where the second 3 goes.

<figure data-figure="shortest-first"></figure>

Once the 3s are together, nothing left can finish the side with the 4. The choice looked fine when it was made.

So make a choice, go on, and take it back if it leads nowhere. This is called backtracking. Here it is in its plainest form: try all four sides for each stick, and check the sides once every stick is laid.

It is correct, because every way to lay the sticks gets tried. But each stick multiplies the number of ways by four. For 15 sticks that is 4¹⁵, about a billion. The time is O(4ⁿ). The space is O(n), for the sticks being tried at one moment.

## Build the sides one stick at a time

The search above repeats itself. It lays the same few sticks in different places, then tries all the rest again. What do we really need to remember about the sticks already laid?

Finish one side before starting the next. Then a square is a single line of sticks. The picture below shows one. Watch the last row.

<figure data-figure="line-up"></figure>

What the current side holds is the total laid so far, modulo the side length. The total depends only on which sticks are used. So **every order of the same sticks leaves the same situation**, and one yes or no covers them all.

Call a group of sticks reachable if its sticks can be laid in some order, side after side, without overfilling any. The empty group is reachable. From a reachable group, any unused stick that fits in the room left gives another. The answer is whether the group of all the sticks is reachable.

The picture below runs this on four sticks, so sixteen groups. Watch how two orders of the same sticks meet in one box.

<figure data-figure="groups"></figure>

The code names each group by an integer with one bit per stick, called a bitmask. Adding a stick only makes the integer larger. So going up from 0, every group is settled by the time we get to it. This is dynamic programming over subsets.

### Why it is correct

If a square exists, lay its sides one after the other. No side is overfilled on the way, so every group along that line gets marked, up to the last.

The other way round, suppose the full group is marked. Then its sticks form a line in which no stick crosses the end of a side. Each side was filled exactly before the next one began, so the line cuts into four equal sides.

The room check does the work here. Five sticks of length 4 have a total of 20, so a side is 5 and no stick is too long. But a 4 leaves room for only 1. Without the check, `five-equal-trap` comes out `true`.

### Cost

There are 2ⁿ groups, and each tries up to n sticks: O(2ⁿ × n) time. For 15 sticks that is about half a million steps, whatever the lengths are. A total and a yes or no for each group take O(2ⁿ) space.
