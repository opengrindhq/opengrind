## Move the line, one turn at a time

The line changes with every turn, and it can go round for ever. The hard part is knowing when to stop.

Start by playing it out. Keep the students in a queue, a list where people leave from the front and join at the back. Offer the top sandwich to the front student. They take it, or they go to the back.

A refused sandwich stays on top. So count the refusals in a row. When everyone still in line has refused the same sandwich, nobody will ever take it, and we stop. A taken sandwich brings up a new one, so the refusals go back to zero.

The picture below plays the fourth example. Watch the grey students, who have refused the sandwich on top. Lunch is over when the whole line is grey.

<figure data-figure="turns"></figure>

Setting the refusals back to zero matters. Without it, this example stops while three students are in line, though one of them wants the sandwich on top. The answer is 2.

### Cost

Each sandwich can be offered to the whole line before someone takes it. That is up to `n` turns for each of `n` sandwiches, so O(n²) time. The queue holds at most `n` students, so O(n) space.

For 100 students this is fast enough. But most turns only move someone who refuses, and we can skip those.

## Count each kind, then walk the sandwiches

A student who steps aside comes back to the front while the same sandwich is still there, unless someone else takes it first. So if anyone in line wants the top sandwich, it will be taken. Where they stand makes no difference.

That means we can forget the order of the line. All we need is how many students want 0, and how many want 1.

Count both kinds once. Then walk the sandwiches from the top. If the count for this kind is above zero, one student takes it, so take 1 off that count. If the count is zero, this sandwich is stuck, and so is everything under it.

At that moment `i` sandwiches have gone to `i` students. The rest, `n - i`, never eat.

The picture below runs this on the same example. The students are in two groups, and each sandwich crosses one student out of its group. Ten turns become four steps.

<figure data-figure="groups"></figure>

### Why it is correct

The counts follow the real line exactly. A sandwich is taken when its count is above zero, and only then. When the count is zero, everyone left wants the other kind, and the top sandwich never changes again.

The order of the sandwiches does matter. In the picture, a 1 lies under the stuck 0, and two students want it, but it is never reached. Comparing only the totals misses this. On `students = [0, 0, 1]` and `sandwiches = [1, 1, 0]`, the totals leave one student without lunch. The answer is 2, because the second 1 blocks the 0 under it.

### Cost

One pass counts the students and one pass walks the sandwiches, so this is O(n) time. There are only two counts, so it is O(1) space.
