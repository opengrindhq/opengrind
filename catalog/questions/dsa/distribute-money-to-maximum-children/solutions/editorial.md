## Greedily allocate eights

Handing out eights is easy. The hard part is the last few dollars: all of them must go to someone, and nobody may end up with 4.

The first idea is to try every way to split the money and count the eights in each. That is hopeless here. With 200 dollars and 30 children, there are more than 10^33 splits.

But we need only the number of eights, not the split. Every child must hold at least 1 dollar. If `money < children`, that can't be done, so the answer is `-1`. Otherwise give each child 1 dollar. From there, every 8 costs exactly 7 more.

So one division replaces the search. The code takes 1 dollar per child off `money`, and what remains is the money to spare. It holds `count` whole sevens, with `rem` dollars left over. No split can have more than `count` children at 8.

The picture below runs these sums on the first example. Watch where the dollars left over go.

<figure data-figure="fill-rows"></figure>

### When the last child is stuck at 4

Sometimes only one child is below 8, and exactly 3 dollars are left over. The picture below shows it with 28 dollars and 4 children.

<figure data-figure="stuck-at-four"></figure>

The answer drops to `count - 1`. The second example is the same case with two children: 8 and 4 is not allowed, so the answer is 0. Code that skips this check fails `four-dollar-trap`.

Having 3 left over is not enough to lose an 8. Here are 14 dollars and 4 children. Watch how the last 3 are split.

<figure data-figure="shared-out"></figure>

Code that takes one off here too fails `rem-three-multiple-remaining`.

### When there is more money than places

Now take 50 dollars and 5 children. Watch the strip under the rows.

<figure data-figure="too-many-dollars"></figure>

One child takes all the extra money, so the answer is `children - 1`. Code that returns `children` fails `excess-money`.

If the sevens match the children and nothing is left over, everyone holds 8. That is the fourth example: 24 dollars, 3 children, answer 3.

### Why every other case reaches the count

What if someone is below 8 and `rem` is not 3? Then one such child takes everything left over. That child holds `1 + rem`, which is at most 7 and never 4. The rest keep 1 dollar each.

So every split has at most `count` eights, and here we have a split that reaches it.

### Cost

The code does one subtraction, one division with its remainder, and a few comparisons. That is O(1) time, whatever the amounts are. It keeps a fixed number of variables, so it is O(1) space.
