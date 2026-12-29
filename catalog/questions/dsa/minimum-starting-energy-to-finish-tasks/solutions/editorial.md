## Do the widest margin first

Every task spends energy, so each one makes the tasks after it harder to start. The order decides which tasks have to wait, and some can wait more cheaply than others.

Fix an order for a moment. When a task's turn comes, the energy spent so far is gone. What is left must reach the task's minimum. So that task asks for a start of at least:

`energy already spent + minimum`

The start we need for the order is the largest of these. We could try every order and keep the best one. But 10 tasks already have over 3 million orders, and there can be 100,000 tasks.

### Which task can wait?

One tempting rule is to do the task with the highest minimum first. The picture below tries it on the fourth example. The blue boxes are a task's **margin**: energy it needs to have but doesn't spend, which is `minimum - actual`. Watch where the margin of `[1, 6]` ends up.

<figure data-figure="highest-minimum-first"></figure>

That order needs 10, but 9 is enough. The high minimum of `[4, 7]` is mostly cost, and a cost has to be paid at some point in any order. The margin is different: it is free if it fits inside energy that later tasks will spend anyway.

Now take those two neighbours and swap them.

<figure data-figure="swap-two"></figure>

The pair costs 5 in either order, so no other task notices the swap. Whichever goes second needs that 5 plus its own margin. So the narrower margin should go second.

That gives the rule: sort the tasks by margin, widest first. The picture below runs it on the same four tasks. Watch the blue part shrink as the grey part grows.

<figure data-figure="widest-margin-first"></figure>

The answer is 9. It comes from the third task, not the last, so we keep the largest need as we go.

### Why it's correct

Take any order. Suppose a task stands right in front of one with a wider margin, and swap the two. The wider one now starts with less spent before it, so it needs less. The other one now goes second. It needs the pair's cost plus its own margin, which is less than the wider one needed there. Every other task needs the same as before.

So the swap never raises the largest need. Keep swapping, and we reach the sorted order. No order beats it. This is called an exchange argument.

Tasks with equal margins can go in either order: the second of the two needs the same start both ways.

One near miss is to add a task's cost before measuring its need. The minimum already includes the cost, so this counts it twice. On `one-task-tight`, a single task `[7, 7]`, it returns 14 instead of 7.

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each task. The sorted copy of the list takes O(n) space.
