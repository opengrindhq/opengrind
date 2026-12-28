## Left to right, using the shorter way round the loop

Each letter has a price for becoming `a`, and the budget rarely covers them all. The hard part is deciding which letters deserve it.

The simplest way is to try every string of the same length and keep the smallest one within distance `k`. That is correct, but there are 26^n strings. Five letters already give almost 12 million, and `s` can have 100.

### The first letter comes first

Dictionary order is decided at the first position where two strings differ. The picture below spends a budget of 2 on `cab` in three ways. Watch the first letter.

<figure data-figure="front-first"></figure>

A smaller first letter beats anything we could do later. So settle the letters from the left, and make each one as small as the budget left allows. Taking the best choice at each position, and never going back, is called a greedy algorithm.

### How small can one letter get?

The best letter is `a`. The alphabet is a loop, so there are two ways to reach it: back through the alphabet, or forward past `z`. If a letter is `down` steps after `a`, the way forward is `26 - down`. The price is the smaller of the two.

The picture below cuts the loop open, with `a` at both ends. Then it asks what `y` can do with a budget of 1.

<figure data-figure="two-ways"></figure>

If the budget covers the price, take `a` and pay. If it doesn't, no `a` is within reach on either side. Then every step back gives a smaller letter, and every step forward a larger one. So go back by all the budget left.

### The whole run

The picture below runs this on `cyjz` with a budget of 8. Its four letters meet four different cases. Watch the green letters: they show which way each letter goes, and how far.

<figure data-figure="walk"></figure>

After `j`, the budget is 0, and the same rule still works. A letter `a` costs 0, so it stays `a`. Any other letter goes back 0 steps, so it stays too.

### Why it's correct

Look at the first letter. No string within the budget has a smaller one, because we took the smallest letter in reach. Any string with a larger one has already lost.

So the answer starts with our letter. The cost of that letter is fixed, so every string that starts with it has the same budget left for the rest. The same argument then settles the second letter, and so on.

### Two near misses

The first wrong idea sees that `j` can't become `a`, leaves it alone, and saves the budget for `z`.

<figure data-figure="save"></figure>

The second counts only the way back, so `y` looks 24 steps from `a`.

<figure data-figure="straight"></figure>

The test `back-round-and-short` catches both. A third mistake is moving a letter part of the way and forgetting to set the budget to 0. On `yz` with a budget of 1, that gives `xa`, which is at distance 2.

### Cost

Each letter is settled once, with a few sums. That is O(n) time. The answer takes O(n) space, and nothing else grows with the input.
