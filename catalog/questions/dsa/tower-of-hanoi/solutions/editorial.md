## Split around the largest disk

The largest disk is at the bottom of rod 1, so it can't move until every other disk is off it. And it can't land on any of them.

Take rod 3 as the rod where all the disks must end. Rod 2 works the same way.

It is tempting to send every disk straight there. The picture below tries that with two disks. Watch what the larger one lands on.

<figure data-figure="straight-there"></figure>

The small disk took the rod that the large one needed. It should have waited on rod 2.

That holds for any number of disks. The largest disk needs two rods: the one it leaves and the one it lands on. So all the smaller disks must be on the third, the spare rod. That gives a plan in three parts:

1. Clear the `n - 1` smaller disks onto the spare rod.
2. Move the largest disk to rod 3.
3. Put the `n - 1` smaller disks back on top of it.

Parts 1 and 3 are the same job with one disk fewer, between two other rods. So the function calls itself for them. This is recursion, and splitting a job into smaller copies like this is called divide and conquer. A job with no disks needs no moves, and that ends the calls.

The picture below runs the plan on three disks. The tree is the whole plan. For any box, the part under its left line happens first, then its own move, then the part under its right line. Watch the spare rod change: it is rod 2 for disk 3, but rod 3 while disks 1 and 2 are being cleared.

<figure data-figure="clear-and-return"></figure>

### Why every move is legal

When disk `k` moves, all the smaller disks are waiting on the spare rod. So nothing sits on disk `k`, and nothing smaller is where it lands. The larger disks never get in the way, because any disk may sit on them.

The trap is in the last part. The smaller disks start from the spare rod now, and the rod the largest one left becomes the spare. Mix those two up and the smaller disks go back to rod 1. The test `two-disks` catches it: disk 2 ends on rod 3 and disk 1 on rod 1.

### Cost

Each extra disk doubles the moves and adds one: 1, 3, 7, 15. For `n` disks that is `2^n - 1`, so the time is O(2^n).

No list can be shorter. The largest disk has to move at least once. Before its first move, all the others must be gathered on one rod. After its last, they must be gathered again. So the smaller job is always done twice.

The rods hold `n` disks, and the calls are at most `n + 1` deep. That is O(n) space, besides the answer itself. The code keeps the rods only so that each move can be seen. The moves come from the plan alone, so you can leave the rods out.
