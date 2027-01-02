## Try every value for each customer

One value can serve several customers, if it has enough copies for all of them together. So each choice changes what is left for the others. We can't tell early which choice is right.

The simplest way is to try them all. Count the copies of each value first. Then serve the customers one at a time. For each one, try every value with enough copies left, and move on to the next customer. When someone can't be served, back up, put the copies back and try another value.

The picture below walks the fourth example. C0, C1 and C2 are customers 0, 1 and 2. Watch the red box: C0 took 6s, and now no value can serve C2.

<figure data-figure="tries"></figure>

Trying choices and undoing them like this is called backtracking. Serving the biggest order first finds dead ends sooner. Two values with the same number of copies left are interchangeable, so each count needs only one try.

It is correct, because every useful choice is tried. But with `k` values and `m` customers there can be `k^m` ways to choose. For 50 values and 10 customers that is about 10^17. The time is O(n + k^m), where `n` is the length of `nums`. The space is O(k × m), for the counts tried at each customer on the path.

Many of those paths repeat work. They serve the same customers from the same values, just in a different arrangement. What follows doesn't depend on that arrangement.

## Bitmask over the customers

So stop asking who got what. Bring in the values one at a time, and after each one ask only which groups of customers can be served so far.

Ten customers make only 1,024 groups. That is few enough to keep a true or false for each.

Now take one group and one new value. **The new value serves some part of the group, and the values before it must already serve the rest.** The part fits when its orders add up to no more than the copies. So try every part, and look up the rest.

The picture below fills a box for each group in the fourth example. The orange box in the top row is the part this value serves. The blue box is the rest, read from the row without this value. When the 9s arrive, watch C0 and C1. Together they want 5, too many for the 9s. But the 9s can serve C1, and C0 was already served.

<figure data-figure="groups"></figure>

In code, a group is a number with one bit for each customer, called a bitmask. C0 is bit 0, C1 is bit 1, so C0 and C1 together are 3. Working out the answer for every such number is called bitmask dynamic programming. The line `sub = (sub - 1) & mask` steps through every part of a group and nothing else.

### Why it is correct

In any way of serving a group, the newest value serves some part of it, perhaps nobody. We try every part, so we can't miss it. The rest is served by earlier values alone, which is what its box says.

The rest must come from the row without this value. Reading the row being filled hands out the same copies twice. On the third example that mistake returns `true`: the same three 4s are handed to all three customers, one after another. The picture below shows that example done right.

<figure data-figure="short"></figure>

Picking values greedily fails too. Take eight 1s, six 2s and orders of 2, 3, 5 and 4. The order for 5 looks best on the 2s, the tightest fit. Then 4 and 3 take seven of the 1s, and nobody can serve the order for 2. The right answer puts 5 and 3 on the 1s, and 4 and 2 on the 2s.

### Cost

For one value, each customer is in one of three places: outside the group, in the part, or in the rest. That makes 3^m pairs of a group and a part, 59,049 for ten customers. Fifty values make about 3 million checks.

The time is O(n + k × 3^m), with `n` for counting the copies. The space is O(k + 2^m), for the counts and the boxes.
