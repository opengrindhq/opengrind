## Sort, then buy at the first uncovered type

Each purchase frees a run of five types: its own and the four above it. The cost depends on where those runs start, and many starting points are possible.

The slow way is to try every set of types to buy, and keep the smallest set that frees everything. Each type is either bought or not, so 20 different types already give about a million sets. We need a rule that picks each purchase without trying the others.

### The order matters

A tempting rule is to read the list as given and buy any flower that isn't free yet. The picture below runs it on `flowers = [5, 1, 3]`.

<figure data-figure="list-order"></figure>

It pays 2, but the answer is 1. A purchase only reaches up, so buying the 5 early did nothing for the 1. The 1 had to be bought anyway, and it would have freed the 5.

So look at the smallest flower first. No larger purchase can ever free it.

### Which purchase frees the smallest flower?

Take `flowers = [9, 6, 1, 14, 5, 10, 15, 9]`, and say 1 is already bought. That freed 1 and 5, so 6 is now the smallest flower left. The picture below compares the two purchases that could free it. Watch how far right each bar goes.

<figure data-figure="choice"></figure>

Buying 5 would free the 6, but it stops at 9. Buying 6 itself reaches 10. That is the insight: **the smallest flower left has to be freed by some purchase, and buying its own type reaches furthest up**.

### The walk

Sort the types, so the smallest flower left is always the next one in line. Buy it, work out how far that purchase reaches, and step past every flower it frees. The first flower beyond the reach is the next one to buy.

<figure data-figure="walk"></figure>

Choosing the best-looking purchase now and never going back is called a greedy approach. This one is safe, as the next part shows.

### Why it costs the least

Every flower we buy is past the reach of the one bought before it. So any two bought flowers are more than four types apart. One purchase frees types that are at most four apart, so it can never free two of our bought flowers. Any plan therefore needs at least one purchase for each of them, and we made exactly that many.

The reach includes its last type. For `flowers = [0, 4]`, buying 0 frees the 4 as well, so the answer is 1. Code that stops at three above the purchase returns 2.

### Cost

Sorting `n` flowers takes O(n log n) time. The walk looks at each flower once, which is O(n), because the inner loop moves the same position forward as the outer one. So the total is O(n log n) time. The sorted copy of the list takes O(n) space.
