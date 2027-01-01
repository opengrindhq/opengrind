## Search for the smallest unmarked value each time

Each query asks for the smallest values that are still unmarked. Every mark changes which ones those are, and there can be 100,000 queries.

One part is easy. Keep the sum of the unmarked values in a running total. When an element gets marked, take its value off. Then each query's answer is ready the moment its marks are done.

To find what to mark, start by doing exactly what the query says. Mark the element at `index`, if it is unmarked. Then look at every position, mark the smallest unmarked value, and repeat that `k` times. Stop early if nothing is left.

The picture below does this on the first example. Each green pick costs a look at all five positions.

<figure data-figure="every-search"></figure>

It is correct, because it is the rule itself. But there can be `n` picks, and each one looks at all `n` positions. A query may also search once and find nothing. That is O(n² + mn) time, or billions of looks for 100,000 values. The marks take O(n) space.

## Walk the sorted order with one pointer

The values never change, and a mark never comes off. So the order from smallest to largest can be worked out once, before the first query.

Line up the positions by value, and by position when values are equal. Then keep one pointer into that line. A query first marks its own element. After that it moves the pointer along, with two cases at each place:

- The position is already marked. Skip it, and don't count it as one of the `k`.
- The position is unmarked. Mark it, take its value off the total, and count it.

The query stops after `k` new marks, or at the end of the line. The next query carries on from the same place.

The picture below runs this on the same example. Watch what lies behind the arrow in the lower row: it is never white.

<figure data-figure="one-walk"></figure>

### Why it's correct

Every position the pointer has passed is marked. It was marked when the pointer got there, or the pointer marked it. And marks stay.

So every unmarked position is still ahead. The first one the pointer meets has the smallest value, and on a tie the smallest position. That is exactly the next element the rule marks. An `index` query can mark something further ahead, but the walk skips it later.

Lining up the values first is a use of **sorting**. Following the queries one by one is called **simulation**.

### The traps

**Counting a skipped element.** The query wants `k` new marks, not `k` places along the line. The picture below makes that mistake on `[2, 1, 3]`.

<figure data-figure="wasted-pick"></figure>

**Ties in the wrong order.** On `[3, 3, 1, 1, 2]` with queries `[4, 1]`, `[2, 2]`, `[0, 1]`, `[1, 5]`, the sums are 7, 3, 0, 0. Put the later position first on a tie, and the second sum comes out as 0. In C++, a sort that compares only the values promises no order for equal ones.

**Subtracting twice.** If the query's own element is already marked, its value has already left the total. Take it off only when the mark is new.

**A large sum.** 100,000 values of 100,000 add up to 10 billion. In C++ and Java that needs a 64-bit integer.

### Cost

Sorting takes O(n log n) time. The pointer moves at most `n` places over all the queries together, because it never goes back. Each query adds constant work of its own. The total is O(n log n + m) time. The line of positions and the marks take O(n) space.
