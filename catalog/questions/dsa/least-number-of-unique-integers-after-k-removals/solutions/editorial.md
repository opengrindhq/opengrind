## Remove one element at a time

Removing an element is easy. Making a value disappear is harder, because every copy of it has to go.

So put the copies of each value in a pile, and count each pile. A pile that is nearly empty is the closest to disappearing. The simplest plan spends the `k` removals one by one, each time on the smallest pile.

The picture below runs this on `arr = [9, 6, 9, 7, 10, 6, 9, 8, 10]` with `k = 5`. Watch the number of values present. It drops only when a pile loses its last copy.

<figure data-figure="one-at-a-time"></figure>

The answer is right, but the work is repeated. Every removal looks at every pile again, even in the middle of clearing one. With `d` different values that is O(n + k × d) time and O(d) space. For 100,000 numbers, mostly different, it can mean billions of looks.

## Clear the smallest groups first

A pile of 3 copies costs exactly 3 removals to clear. Anything less clears nothing. So think in whole piles: each one has a price, its size, and each one cleared lowers the answer by one.

Which piles should we buy? The large ones may look tempting, since they hold the most copies. The picture below tries them first. Green shows the pile cleared at each step and the removals it cost.

<figure data-figure="largest-first"></figure>

Five removals bought only two values. Every pile lowers the answer by the same amount, one, so the cheapest piles are the best buy.

Sort the pile sizes and walk from the smallest. While the removals left cover the next pile, clear it and pay its size. Taking the cheapest choice at each step like this is called a greedy algorithm. Watch the removals run down as the piles grow.

<figure data-figure="smallest-first"></figure>

The same five removals now clear three values, and two stay.

### Why nothing is missed

Say some plan clears `m` values. It pays for `m` piles, and no `m` piles cost less than the `m` smallest. So if any plan can clear `m` values, the smallest `m` piles can be cleared too.

Stopping at the first pile that doesn't fit is also safe. Every later pile is at least as big. The removals left over must still be spent, but they only shrink the piles that stay.

One detail is easy to get wrong. A pile exactly as big as the removals left can be cleared. On `arr = [1, 1, 2, 2, 2]` with `k = 2`, both 1s go and the answer is 1. Code that asks for strictly fewer copies returns 2.

### Cost

Counting the copies takes O(n) time. Sorting the `d` pile sizes takes O(d log d), and the walk looks at each size at most once. That is O(n + d log d) time. The counts and the sorted sizes take O(d) space.
