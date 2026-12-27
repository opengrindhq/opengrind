## Play the moves out

Many machines pass dresses in the same move, and each can go left or right. Trying every choice is hopeless. So first ask what has to happen, whatever we choose.

The share is easy: the total divided by `n`. If it doesn't divide evenly, the answer is -1.

Now look at one gap between two neighbours. It is the only way in or out of the machines on its left. If they hold too few dresses, the missing ones must cross it to the left. If they hold too many, the extra ones must cross it to the right.

The picture below does this for `machines = [0, 0, 11, 5]`. Watch the gap where 8 dresses must cross.

<figure data-figure="gaps"></figure>

A dress that crosses a gap is passed by the machine it leaves. So we now know how many dresses each machine has to pass, and which way.

Then play the moves. In each one, every machine that holds a dress and still has one to pass, passes one. Count the moves until nobody has any left.

<figure data-figure="moves"></figure>

This gives the right count, but it is slow. Machines can hold 100,000 dresses, and for 10,000 machines the count can reach hundreds of millions of moves. Each one goes over the whole row: O(n × moves) time and O(n) space.

## Balance the flows

Look at the machine with the most to pass. It started with 8, passed one in every move, and all was done after 8 moves. So we don't have to play them. **The answer is the most dresses any one machine has to pass.**

### Why the busiest machine never waits

A machine has to wait only when it is empty. Say the busiest machine is empty and still has `m` to pass. It must also end with its share, so more than `m` dresses have to come to it.

It passes to one side at least, so they all come from the other side. Then that neighbour has more than `m` to pass, so this one was not the busiest.

So every busiest machine passes a dress in every move, and the largest count falls by 1 each time.

### Finding it in one pass

A machine's surplus is what it holds minus the share. Add the surpluses from the left. After each machine, the total is the net number of dresses that must cross the next gap. Below 0 means they go left. This running total is a prefix sum.

If a machine passes to just one side, it passes exactly what crosses that gap. So take the largest total, ignoring its sign.

<figure data-figure="walk"></figure>

The largest surplus here is 7, but the answer is 8. Machine 2 also passes on a dress that came from machine 3.

A machine that passes to both sides needs one more check. It receives nothing, so everything it passes is its own surplus. The picture below shows this on `machines = [0, 6, 0]`.

<figure data-figure="both-ways"></figure>

So the answer is the largest of every gap's count and every surplus. Leave out the surplus, and this row gives 2 instead of 4.

Don't ignore the sign of a surplus, though. A machine that is short can receive from both sides at once. On `machines = [3, 0, 3]`, the middle machine is 2 short, but one move is enough.

### Cost

There is one pass for the total and one over the machines, with a few additions each. That is O(n) time. Only a few numbers are kept, so it is O(1) space.
