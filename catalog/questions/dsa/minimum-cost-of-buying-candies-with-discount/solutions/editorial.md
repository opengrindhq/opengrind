## Scan for the most expensive candy left

Any three candies can share a deal, so there are many ways to group them. Which groups save the most?

The candies cost the same total however we group them. So paying the least means getting the most value free. We want the free candies to be expensive ones.

A candy can only be free if two others cost at least as much. So the way to earn an expensive free candy is to pay for even more expensive ones first.

That gives a simple plan. Find the most expensive candy left and pay for it. Do that once more. Then take the next most expensive one free, and start again.

The picture below runs this on `cost = [7, 3, 9, 4, 4, 1, 8]`. Watch the row at the bottom fill up as candies are taken.

<figure data-figure="scan"></figure>

The total is 26. But every step scans all `n` candies to find one, so the time is O(n²). The marks for taken candies use O(n) space.

Now look at the bottom row again. It came out from highest to lowest. We did a slow sort without calling it one.

## Sort high to low, make every third free

Sort the costs once, from highest to lowest. Then the candies already stand in the order we take them: pay, pay, free, over and over. Every third candy is free.

The sorted row also shows why no plan saves more. Each free candy needs **two paid ones of its own that cost at least as much**. Counted from the most expensive end, at most one candy in three can be free.

The picture below walks the sorted row. Watch each brace close over one free candy and the two that earned it.

<figure data-figure="thirds"></figure>

A rule that always takes the best choice now, and never undoes it, is called a **greedy** algorithm.

### Why it's correct

Take any plan and look at its most expensive free candy. It and its two paid partners make three candies at that price or more. So it can cost no more than the third candy in our sorted row.

The plan's second most expensive free candy has two free and four paid candies at its price or more, counting itself. That makes six, so it can cost no more than our sixth candy. The same count holds for every free candy after that.

We take exactly the third, the sixth and so on. So no plan gets more value free. Candies with equal prices can swap places without changing any total.

### The traps

**Dealing in the order given.** Each deal of three neighbours is fair, but an expensive candy may end up paid for beside cheap ones. The picture below shows it on the same candies.

<figure data-figure="near-miss"></figure>

It returns 32, but the answer is 26.

**Making the cheapest candies free.** With four candies there is one free one. On `[4, 9, 2, 8]`, giving away the 2 costs 21. Giving away the 4 costs 19.

**Making the first of each three free.** On `[10, 2, 3]` that returns 5, by taking the 10 free. But the 10 costs more than both paid candies, so the shop says no. The answer is 13.

### Cost

Sorting `n` costs takes O(n log n) time. The pass after it looks at each candy once, which is O(n). So the total is O(n log n) time. The sorted copy takes O(n) space.
