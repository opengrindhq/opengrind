## Fill each question mark with the least-used letter, then sort

One question mark can take 26 letters, and each choice changes what every later copy of that letter costs. Trying every filling means 26 × 26 strings for two marks, and nearly 12 million for five.

But look at what a letter really costs. The first a costs 0, the second 1, the third 2, wherever they stand. The picture below puts the same four letters in two orders.

<figure data-figure="same-letters"></figure>

**The penalty depends only on how many copies of each letter the string ends up with, not on where they are.** That splits the question in two:

1. Which letters should fill the marks, so that the penalty is smallest?
2. In which order should they go, so that the string is smallest?

### Which letters

One more copy of a letter costs the number of copies already there. So count the letters in the string first. Then, for each question mark, pick the letter with the fewest copies and add one to its count. When several letters tie, take the smallest.

The picture below does this for the fourth example, whose letters are almost the whole alphabet. Watch the last row: once x, y and z have a copy each, no letter is free any more.

<figure data-figure="pick"></figure>

The picks are x, y, z and b. They add 0 + 0 + 0 + 1 to the penalty.

### In which order

The picks came out as x, y, z, b. Placed in that order, the string would start with x. Any order of the same letters has the same penalty, so sort them first. Then fill the marks from left to right.

<figure data-figure="fill"></figure>

Writing each pick straight into its mark is the usual mistake. It passes the first three examples, because there the picks happen to come out sorted. It fails `alphabet-run`, where the last pick is an a.

### Why it's correct

Every letter has a list of prices: its next copy costs c, the one after that c + 1, and so on. Each question mark buys one copy. Prices only go up, so buying the cheapest copy on offer never hides a cheaper one. After k picks we hold the k cheapest copies there are, and no filling has a smaller penalty. Making the cheapest choice each time, and never undoing it, is called a greedy algorithm.

Two fillings can tie on penalty. They then differ only in which letters got a copy at the highest price paid. We gave those to the smallest letters, so our sorted picks are the smallest too. The first mark gets the smallest pick, the second the next, and no other order beats that.

### Cost

Let n be the length of the string. Each pick has to find the smallest of 26 counts. A scan of the counts does it in 26 steps, and a min-heap, which hands over the smallest item quickly, in about 5. Both are constant, so all the picks take O(n) time. Sorting them takes O(n log n), so that is the total.

The counts take fixed space. The picks and the answer take O(n).
