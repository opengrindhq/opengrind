## Count what one move does to the gap

`x` is what we want, yet `num` changes under it in every move. So it isn't clear how far above `num` we may start.

The slow way tries every `x` from `num` up to a limit that is surely high enough, and plays every possible list of moves. One move has four ways to go: `x` up or down, with `num` up or down. That makes 4 × 4 × 4 = 64 lists for three moves, and the count grows four times with every extra move. At `t = 50` it would never finish.

We don't need the lists. What matters is the **gap**, how far apart `x` and `num` are. They are equal when the gap is 0. The picture below plays each kind of move once. Watch the gap column.

<figure data-figure="ways"></figure>

Only one way helps: `x` goes down while `num` goes up. Both ends of the gap move in, so it shrinks by 2. The other ways keep it the same or make it wider.

So make that move all `t` times. Together the moves take `2t` off the gap, and the widest gap that can reach 0 is `2t`. The largest `x` is `num + 2 * t`. For `num = 10` and `t = 3` that is 10 + 2 × 3 = 16. Watch the two numbers meet.

<figure data-figure="meet"></figure>

**Why nothing larger works.** No move takes more than 2 off the gap. A larger `x` starts with a gap wider than `2t`, so some of it is left after `t` moves. The next picture starts `x` one larger.

<figure data-figure="high"></figure>

**Two traps.** The first is counting 1 for each move, as if only one number changed. On `num = 7` and `t = 1` (the test `one-move`) that returns 8. But the best move from 8 and 7 gives 7 and 8: they swap places and don't meet. The answer is 9, since 9 and 7 meet at 8.

The second trap is keeping `num` at 50 or below while it moves. The constraints are only for the input. The test `big-num-one-move` catches this one.

<figure data-figure="cap"></figure>

**Cost.** The code does one multiplication and one addition, whatever the input. The time is O(1), and so is the space. The slow way's work grows with every move, and here it is gone: nothing is played out.
