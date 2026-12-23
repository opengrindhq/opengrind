## Walk each group from one stone

A bad first move can cost you. In the first example, `[3, 4]` has a partner on each side. Take it away first, and the other two share nothing, so only one stone goes. Taking an end first lets two go. Trying every order is far too slow.

So look at which stones are linked, not at the order. Start at any stone. Go to its partners, then to their partners, until nothing new turns up. That is one **group**. No stone outside it shares a row or a column with a stone inside it.

Call the stone that led us to another its finder. Remove the stones in reverse, the last one found first. Each stone's finder was found earlier, so it is still on the plane at that moment. Every removal is allowed, and only the starting stone is left.

That last stone can't go. It has no partner in its own group, and none outside it. So **every group keeps exactly one stone**.

The picture below walks the fourth example. Watch the arrows: each blue stone points at its finder.

<figure data-figure="walk"></figure>

A group of `k` stones gives up `k - 1`. Add that up over the groups.

### Cost

Each stone is listed once, and is then compared with every other stone. That is O(n²) time. The marks and the list take O(n) space.

## Join rows and columns with union-find

We don't need the walk itself, only the number of groups. The answer is the number of stones minus that number.

The slow part was comparing stones with stones. **Partners always meet on a row or a column, so join the lines instead.** A stone at `(2, 1)` lies on row 2 and column 1, so it links those two. Two stones are in the same group exactly when their lines end up joined.

To keep track of the groups, give each row and column a parent. One that is its own parent is a root, and it names its group. To find a line's root, follow parents to the top.

For each stone, find the root of its row and the root of its column:

- **Different roots:** two groups. Point one root at the other, and they become one.
- **The same root:** earlier stones already joined these lines. Nothing changes.

This structure is called union-find. The picture below runs it on the same example. Each stone read becomes one line in the graph. Watch `(0, 1)`: its row is in one group and its column in another, so it pulls them together.

<figure data-figure="join"></figure>

At the end, count the roots among the rows and columns that hold a stone. Seven stones in three groups leave three behind, so four can go.

### Near misses

- **Using only rows** returns 0 on `column-pair`, where two stones share a column. One of them can go.
- **Counting every stone that has a partner** returns 2 on `row-pair`. After the first goes, the second has no partner, so the answer is 1.
- **Giving row 0 and column 0 the same name** joins two stones that share nothing, on `row-column-mixup`. It returns 1, but the answer is 0. The Python code names them `r0` and `c0`. The others add an offset to every column.

### Cost

Each stone costs two walks up to a root. On the way, the code points each line it passes at its grandparent, so later walks are shorter. This is called path halving. With it, `n` stones take O(n log n) time at worst, and close to linear in practice.

The Python map holds only rows and columns with a stone, so it takes O(n) space. The other three use an array with a slot for each of the 20,002 possible lines. That size is fixed by the limits, and setting it up costs the same for any input.
