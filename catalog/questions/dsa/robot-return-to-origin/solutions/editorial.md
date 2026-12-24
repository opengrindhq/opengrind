## Track both axes with two totals

A walk can have 20,000 moves. It can wander, cross itself and pass the origin many times. It's tempting to remember the path, or every cell visited.

But the question asks only where the robot stands at the end. A place on a grid is two numbers: how far up it is, and how far right. So keep just those two:

- `vertical` is the ups minus the downs. `U` adds one, `D` takes one away.
- `horizontal` is the rights minus the lefts. `R` adds one, `L` takes one away.

Each letter changes one total by one. So a `D` takes back a `U`, and an `L` takes back an `R`, however many moves come between them.

The picture below reads the first example, `URDL`. Each ruler shows one total. Watch each marker leave 0 and come back.

<figure data-figure="round-trip"></figure>

Both totals end on 0, so the robot is home. The third example, `RLUD`, has the same four letters in another order. Its path is different, but its totals end on 0 as well.

### Why it's correct

After every letter, the two totals are exactly the robot's position. So it is on the origin when both are 0, and only then. The order can't matter, because adding the same ones and minus ones in any order gives the same sum.

### Why it takes two totals

A step sideways can't be undone by a step up or down. The next picture reads `RRDU`, where the downs and ups match but nothing takes back the rights.

<figure data-figure="left-over"></figure>

This is the test `sideways-leftover`. Code that checks only the ups and downs returns true here, but the robot is two cells to the right.

One shared total for all four letters fails too. On `UL`, the test `mixed-axes`, it adds one and takes one away. It ends on 0, while the robot is one up and one left of the origin.

### Two more traps

**Stopping early.** Check the totals after the last letter, not inside the loop. In `zigzag-diag` the robot is back on the origin after two moves, but it ends one step above it.

**Asking for the same way back.** The robot doesn't have to retrace its steps. In `square-loop`, `DLUR`, it goes round a square and still ends at home.

### Cost

The loop reads each of the `n` letters once and does constant work for it. That is O(n) time. Only the two totals are kept, so it takes O(1) space.
