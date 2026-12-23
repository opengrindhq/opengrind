## Try every subset

A valuable item can be a bad pick. It may use up room that two smaller items would have filled better.

So start with the method that can't be fooled: try every group of items. Weigh each group, skip the ones that are too heavy, and keep the largest value among the rest.

The picture below uses three items worth 30, 20 and 45, weighing 3, 2 and 4. The bag holds 5.

<figure data-figure="groups"></figure>

The 45 has the highest value, and the most value for its weight. Yet the best group leaves it out.

Each item is in or out, so `n` items make 2ⁿ groups. Adding up one group takes O(n), so the time is O(2ⁿ · n). With 500 items it would never finish. One group is held at a time, which is O(n) space.

## One row of best values

Look at that table again. Its lower half is the upper half with the 45 added to each group. So for the last item there are only two cases:

- **Leave it out.** The best total is whatever the earlier items could do with the same room.
- **Put it in.** We get its value, plus the best the earlier items could do with the room that is left.

Neither case needs to know which earlier items were picked. It needs one number: their best total for a given room. So keep that number for every room from 0 to `capacity`, and add the items one at a time.

The picture below builds one row for each item. Watch where the arrow comes from. It shows whether leaving the item out or putting it in won that box.

<figure data-figure="table"></figure>

Saving the answers to smaller cases and building on them is called dynamic programming. This table is the 0/1 knapsack: each item is used zero times or once.

### One row is enough

Each row only reads the row above it. So we can keep a single row, `best`, and write over it in place:

`best[room] = max(best[room], value + best[room - weight])`

Now the order of the rooms matters. The next picture has a bag that holds 6, and two items. One is worth 10 and weighs 3. The other weighs 8, so it can never go in. The picture visits the rooms from small to large.

<figure data-figure="up"></figure>

Box 3 already had the 10 in it when box 6 read it. The answer came out as 20, but there is only one 10.

Visit the rooms from large to small instead. Each box reads a smaller one, and the smaller ones haven't been changed yet.

<figure data-figure="down"></figure>

### Why it's correct

Any choice of items either leaves the newest one out or puts it in. Each box tries both and keeps the larger. Both numbers it reads are already the best for the items before. So after each item, every box is the best for the items so far, and `best[capacity]` ends as the answer.

Greedy picks fail because an item can't be split. With values `[60, 100, 120]`, weights `[10, 20, 30]` and capacity 50, taking the best value per weight first gives 160. The answer is 220. With values `[10, 6, 6]`, weights `[10, 5, 5]` and capacity 10, taking the most valuable first gives 10. The answer is 12.

### Cost

Each of the `n` items visits at most `capacity` rooms, and each visit is constant work. That is O(n · capacity) time, or at most 500 × 1,000 = 500,000 visits. The row has `capacity + 1` boxes, so the space is O(capacity).

The time grows with the capacity itself, not only with the number of items. For a capacity in the billions, this table would be too big.
