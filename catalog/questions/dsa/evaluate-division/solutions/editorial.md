## Search from the first name

The value you are asked for is often in no equation. In the fourth example, nothing says what `a / d` is. You have to build it from the equations you do have.

Suppose you know `a / b` and `b / d`. Multiply them, and `b` cancels: `a / b × b / d = a / d`. So a chain of equations from one name to the other gives the answer. The question becomes how to find a chain.

### First try: follow the equations as written

Draw each name as a point, and each equation `A / B` as an arrow from `A` to `B` that carries its value. Then walk along the arrows from the query's first name. The picture below does that for both queries of the fourth example.

<figure data-figure="one-way"></figure>

The second query gets stuck next to its goal. The equation we need is `d / b`, and we stand at `b`. The test `reverse-query-trap` fails for the same reason.

### Use every equation both ways

An equation holds two facts. If `d / b` is 5, then `b / d` is 1 ÷ 5 = 0.2. So each equation gives a second arrow, going back, with one divided by its value.

<figure data-figure="both-ways"></figure>

Now start at the query's first name with the value 1. To follow an arrow, multiply the value you carry by the arrow's value. At every name you then hold the first name divided by that one. At the goal, that is the answer.

The picture below runs both queries again. Watch the value each name waits with, and what happens at `b` this time.

<figure data-figure="carry"></figure>

This is a graph search. The code keeps the waiting names in a stack, so the newest is taken first, which makes it a depth-first search. A queue would give the same answers.

### Why it's correct, and what breaks it

Each step multiplies by one true ratio, and the name in the middle cancels. So the value carried to a name is always right. The equations never contradict each other, so a second way to a name would bring the same value. That is why a name is added once and then skipped.

The search tries every name that any chain can reach. If the goal isn't among them, the equations don't settle the query, and the answer is `-1.0`.

An unknown name has no arrows at all. Check for it before you start, or `w / w` comes out as 1. The test `unknown-self-trap` catches that.

Each query needs its own set of seen names. With a shared set, the second query of the first example finds every name already seen and returns `-1.0`.

### Cost

With V names and E equations, one query visits each name and each arrow at most once, so it takes O(V + E). For Q queries that is O(Q × (V + E)) time. The arrows, the waiting names and the seen names take O(V + E) space.

With many more queries, search each separate group of names once and store every name's value against one name of its group. Two names in one group then need a single division. That is more code than 20 queries need.
