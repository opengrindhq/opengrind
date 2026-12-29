## Try every count of every topping

A dessert is a base plus a mix of toppings, and the best mix isn't obvious. Always adding the dearest topping can jump past a better total. So the plain approach is to build every mix and compare them.

Take the toppings one at a time. For each, branch three ways: take none, one or two. When every topping is decided, the dessert is finished. Compare its cost with the closest one so far. On a tie, keep the lower cost.

One shortcut is free. Prices are positive, so once a dessert reaches the target, more toppings only move it further away. Compare it, then stop that branch.

The picture below runs this on the fourth example: bases 1 and 7, toppings 4 and 2, target 6. Purple is the dessert being compared, and orange is the closest so far. Watch the total 5 come up twice.

<figure data-figure="every-count"></figure>

It is correct, because every dessert is either compared or skipped as worse than one already compared. But each topping multiplies the branches by three. Ten toppings make up to 3¹⁰ = 59,049 mixes for each base. That is O(n × 3ᵐ) time for `n` bases and `m` toppings. The recursion goes one call deeper per topping, so it takes O(m) space.

## Mark the sums the toppings can make

In the picture, one topping of 4 and two toppings of 2 cost the same. From there on, both mixes behave alike. **Only the sum matters, not the toppings that made it, so each sum needs to be kept once.**

Keep a row of marks, one for each possible sum. At first only 0 is marked. For each topping, build a new row: every marked sum moves on by zero, one or two times its price.

How long must the row be? Take the plain base closest to the target, and call its distance `d`. A dessert above `target + d` is further away than that plain base, so it can never win. That gives a cap: ignore every topping sum above `target + d`. Here base 7 is 1 away from 6, so the cap is 7.

The picture below fills the rows for the same example. Each step reads an orange box and marks a purple one. Watch what happens when 4 is made a second time.

<figure data-figure="sums"></figure>

This is a subset-sum table, where each item can be used up to twice. Its last row serves every base, so the toppings are worked through only once.

What is left is short. Add each marked sum to each base, and keep the closest cost.

<figure data-figure="pairs"></figure>

### Why nothing is missed

The last row marks every topping sum up to the cap, because each topping was tried at all three counts from every earlier sum. The sums above the cap belong to desserts that lose to a plain base. So the winner is always among the pairs we compare.

Two details matter:

- **The cap is not the target.** With base 3, a topping of 9 and target 8, the answer is 12: it is 4 away, and the plain base is 5 away. A row that stops at 8 never sees the 9.
- **The new row is separate from the old one.** If a topping's marks go into the row being read, the same topping is added again from its own marks. It is then taken more than twice.

### Cost

Call the cap `C`. Each of the `m` toppings scans a row of `C + 1` boxes and makes at most three marks from each. Each of the `n` bases then reads the last row once. That is O((n + m) × C) time. Two rows are kept at a time, so it takes O(C) space.

With these limits `C` stays below 20,000. One more topping adds one more scan, where the first approach did three times the work.
