## Count the totals above each one

The tree gives us nodes, but `k` asks about levels. So there are two jobs: get one total for each level, then find the one in place `k`.

### One total for each level

Nothing in the tree links two nodes on the same level. But every node on a level is a child of a node on the level above. So while we add up one level, we can collect the next.

Keep the waiting nodes in a queue, a line where we take from the front and add at the back. When a level starts, the queue holds that level and nothing else. Take out that many nodes, add their values, and put their children at the back. The C++, Java and JavaScript code puts the children in a second list, which does the same job.

This walk is called breadth-first search, or BFS.

The picture below takes one whole level per step. Watch the orange nodes: they are always exactly the next level.

<figure data-figure="level-totals"></figure>

Every approach here starts with this walk. If it finds fewer than `k` totals, the answer is `-1`.

### Finding place k

The simplest test for a total uses two counts: how many totals are bigger, and how many are at least as big. Equal totals fill the places in between. If fewer than `k` are bigger and at least `k` are as big, this total is in place `k`.

Watch the first count rule out totals that are too small, and the second rule out one that is too big.

<figure data-figure="two-counts"></figure>

The second count is there for repeats. In the picture, both 9s share places 2 and 3.

### Cost

The walk is O(n) for `n` nodes. Then each of the `L` totals is compared with all the others, so the time is O(n + L²). A chain of 60,000 nodes has 60,000 levels, which can mean billions of comparisons. The queue and the totals take O(n) space.

## Sort the level totals and read position k

Counting compares the same totals again and again. Sorting puts them all in place once.

Sort the totals from largest to smallest. Place `k` is then at index `k - 1`, since a list counts from 0.

Don't drop repeats on the way. It is tempting to put the totals in a set, but each level needs a place of its own. The picture below shows the set going wrong on `[9, 4, 5, 3]` with `k = 2`.

<figure data-figure="dropped-repeat"></figure>

Sorting `L` totals takes O(L log L), so the whole time is O(n + L log L), with O(n) space. That is fast enough here. Still, it puts every total in order when we want only one of them.

## Keep the k largest totals in a min-heap

Once we have seen `k` bigger totals, a total can never reach place `k`. Later totals can only push it further down. So we can forget it at once.

That leaves `k` totals to keep, and only the smallest of them matters. It is the bar a new total must beat. A min-heap is a container that always has its smallest item in front, so it hands us that bar.

Offer the totals one at a time:

- While the heap holds fewer than `k`, put the total in.
- After that, compare it with the front. If it is bigger, it replaces the front. If not, skip it.

The picture below runs this with `k = 2`. Watch the blue band rise, and never fall.

<figure data-figure="keep-k"></figure>

### Why it's correct

A total leaves, or is never let in, only when `k` totals at least as big are kept. So at the end the heap holds the `k` largest totals, and the smallest of those is in place `k`.

A tie with the front can be skipped. Swapping a 9 for another 9 changes nothing. With `k = 3` there would be room, and the heap would hold both 9s. So repeats still take their own places.

The bar must be the smallest kept total. A max-heap has the largest in front, so on the first example it returns 13. The answer is 9.

### Cost

The walk takes O(n). Each total costs at most O(log k) in the heap, so the time is O(n + L log k).

The heap holds `k` totals, but the walk still needs its queue, and we keep the list of totals. So the space is O(n).
