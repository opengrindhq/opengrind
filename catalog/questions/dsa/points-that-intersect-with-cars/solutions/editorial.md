## Mark every covered point

Cars can overlap, so one point may sit under several cars. It must still count once.

That rules out the quick answer, adding up the lengths. The picture below tries it on the first example, `nums = [[2, 5], [4, 6], [9, 10]]`. Watch points 4 and 5.

<figure data-figure="add-lengths"></figure>

So we need to remember which points we have already counted. A set does that: it keeps one copy of each value, however often we add it. Visit every point of every car and put it in the set. The size of the set is the answer.

<figure data-figure="mark-points"></figure>

Every covered point is visited, because some car covers it. No other point ever goes in. So the set holds exactly the covered points.

The cost is the repeated visits. Call the number of cars `n` and the number of points on the line `m`. Each car may cover the whole line, so this is O(n × m) time. The set holds at most `m` points, so it is O(m) space. Here that is at most 100 × 100 = 10,000 visits, which is fast enough.

## Sweep with a difference array

A long car costs many visits, yet little happens along it. The number of cars overhead changes only where a car starts, or just past where one ends. If we write down those changes, we can add them up later and never walk along a car.

So give each point a box, `change`, that begins at 0. For each car, add 1 at `start` and take 1 away at `end + 1`. The picture below does this for the same three cars.

<figure data-figure="write-changes"></figure>

Now walk the line from 1 to 100, adding each box to a running total. The total is the number of cars over that point. If it is above 0, the point counts, whether one car is there or ten.

The picture stops at each point that counts. Watch the totals agree with the blue cells above them, and the points with no car get crossed out.

<figure data-figure="sweep"></figure>

A row of changes like this is called a difference array. The running total over it is a prefix sum.

### Why it's correct

Take one car and one point. Before its start, the car has added nothing to the total. From its start to its end, it has added 1. Past its end, the 1 has been taken away again. So the total counts exactly the cars that cover the point, and the order of the cars doesn't matter.

Two details are easy to miss:

- **The 1 comes off past the end, not at it.** With `nums = [[1, 1]]`, taking it off at `end` puts both changes in box 1. They cancel, and the code returns 0 instead of 1.
- **The boxes go up to 101.** A car can end at 100, and its second change goes in box 101. The code keeps 102 boxes, numbered 0 to 101.

### Cost

Each car makes two writes, and the walk reads each point once. That is O(n + m) time. The boxes take O(m) space. With these limits both approaches are quick. This one pulls ahead when there are many long cars.
