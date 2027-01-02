## Try every plan, from the last hour back

Each hour has a better drink, but taking it may cost an hour. Whether a switch pays off depends on the hours around it.

Start from the last hour and say which drink it uses. Say it is A. What was the drink before it?

- It was A, one hour earlier. Staying costs nothing.
- It was B, two hours earlier. The hour between was lost to the switch.

Every boost is at least 1, so resting any longer never helps. So there are only two earlier totals to look at. Take the better one and add this hour's boost. Each of those totals asks the same question about an earlier hour.

The picture below does this for the third example, once for a last hour on A and once for B. Each step adds the purple box's boost to the total of the blue box under it.

<figure data-figure="plans"></figure>

It is correct, because every plan worth trying is a path in one of the two trees. But the same boxes come back again and again. Three hours need 8 boxes, 20 hours need 35,420, and 30 hours need over 4 million. That is at most O(2^n) time, since each box opens at most two more. The recursion goes `n` calls deep, so it takes O(n) space.

## Track the best total for each drink

There are only two different boxes for each hour: one ending on A and one ending on B. So work each out once, from hour 0 forward, and keep it.

It is tempting to keep only one total per hour, the best of the two. The picture below tries that on a small case. Watch the red boxes.

<figure data-figure="lost-hour"></figure>

One total forgets which drink came last, so a switch looks free. Two totals remember it:

- **Ending on A** is A's boost plus the larger of A's total one hour back and B's total two hours back.
- **Ending on B** is the same, with the drinks swapped.

The picture below fills both totals for the fourth example. The blue boxes are the earlier totals it builds on, and an arrow marks each switch.

<figure data-figure="totals"></figure>

Building answers from smaller answers that are kept is called dynamic programming. Here the thing we keep for each hour is the state: which drink came last.

### Why nothing is missed

Take any best plan that drinks A in this hour. Cut off this hour, and what is left ends on A one hour back or on B two hours back. Both of those totals are already the largest possible. So adding the boost to the larger one can't be beaten.

Some best plan also drinks in the last hour. If a plan rested there, you could stay on its last drink and gain at least 1 more. So the answer is the larger of the two final totals.

Forgetting the lost hour is the usual mistake. On A = `[5, 1, 1]` and B = `[1, 1, 4]` it gives 10, but the answer is 9.

### Cost

Each hour does a fixed amount of work, so this is O(n) time. The two lists hold one total per hour each, so it is O(n) space. Only the last two hours are ever read, so four numbers would do, which makes it O(1).

The total can reach 100,000 × 100,000, or 10 billion. In C++ and Java, keep it in a 64-bit integer.
