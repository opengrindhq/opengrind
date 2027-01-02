## Every value after one step, two steps, and so on

Adding, subtracting and XOR can be mixed in any order, and entries can be reused. So the routes never run out. Going straight toward the goal doesn't work either: an XOR may be the only way to land on it.

What one step can do is easy to list. From one value, each entry gives three landings. A landing outside 0 to 1000 is a dead end, since no step can start there.

But take care with the goal. It may lie outside the range and still be reached by the last step. The picture below drops every landing outside the range first, on the test `one-step-above`. Watch what happens to the goal.

<figure data-figure="range-first"></figure>

So compare each landing with the goal first, and check the range second.

Now go round by round. List every value one step can land on. From those, list every value two steps can land on, and so on. The first round that lands on the goal is the answer.

The picture below does this for the fourth example: from 1 to 11, with the entry 3. Watch the orange cells, which are old values coming back.

<figure data-figure="rounds"></figure>

Two things need care. Within a round, write each value once, or the list multiplies. And stop at some point, since the goal may be out of reach. A shortest route never starts from the same value twice, because the loop between could be cut out. There are only 1001 values to start from, so 1001 rounds are enough.

The cost is the repeats. One round can try `n × 1001` values and entries, and there can be 1001 rounds. That is O(n × 1001²) time, a few billion moves for 1000 entries. Each list holds at most 1001 values, so the space is O(1001).

## Breadth-first search over values

What you can do from a value depends only on the value, not on how you got there. So arriving again, later, offers nothing new. Each value needs its moves tried once, on its first arrival.

So write each value down when it is first reached, with its steps. Keep the reached values in a queue: a line where new ones join at the back and the front one leaves first. Take the front value and try every entry on it. A new landing gets one step more than the value it came from, and joins the back.

The picture below makes the same trip, from 1 to 11. Every value is now taken at most once.

<figure data-figure="each-once"></figure>

This is breadth-first search. Each value is a place, each move is a road, and the search spreads out evenly from the start.

### Why the first arrival is the fewest

The queue starts with the only value 0 steps away. Its landings, 1 step away, join behind it. Theirs, 2 steps away, join behind those. So values leave the queue in order of steps.

When a move lands on the goal, every value with fewer steps has already had all its moves tried. None hit the goal, so no shorter route exists.

Write the number when a value joins the queue, not when it leaves. Otherwise the same value can join many times while it waits.

### When the goal can't be reached

The queue runs empty once every reachable value has been taken, and the answer is -1. In the third example, every entry is even, so an odd start stays odd. The goal 6 is never found.

### Cost

At most 1001 values leave the queue, and each tries three moves for every entry. That is O(n × 1001) time, about 3 million moves for 1000 entries. The record of steps and the queue hold at most 1001 values each, so the space is O(1001).
