## Place the largest number first

Each number k has one simple rule: k numbers sit between its two copies. The hard part is that all the copies share one row of 2n spots. A number that fits now can leave no room for a later one.

The simplest way is to write out every order of the 2n numbers and test each one. For n = 3 there are only 90 orders. For n = 20 there are about 8 × 10^41, and nearly all of them break the rule at once.

**The two copies of k move as one pair.** If the first copy goes in spot `start`, the second must go in `start + k + 1`. So we choose one spot for each number, not two, and never build a row with a wrong gap.

Place the numbers from largest to smallest. Test the pairs from the left, and use the first one with both spots free. The picture below does this for n = 3. Watch what makes a pair fail.

<figure data-figure="walk"></figure>

### When a number has no place

For n = 3 every number found a place at once. That is luck. The picture below runs the same search for n = 4. Watch the line where 1 has nowhere to go.

<figure data-figure="take-back"></figure>

When a number has no place, we take back the one placed before it and test that number's next pair. This is called backtracking. In the code, `place(k)` returns false when k has run out of pairs. The caller then sets both spots back to 0 and moves on. Freeing only one spot leaves a stray copy behind, and the test `seven` catches it.

### Why the largest first

A large number has few pairs to choose from. For n = 20, the number 20 has 19 pairs and the number 1 has 38. Placing the hard ones first shows a bad choice early, while little work hangs on it. For n = 16 this order makes 494 calls. Smallest first makes over a million.

### When no arrangement exists

To be sure there is no answer, the search has to fail on every choice. For n = 13 that takes 94 million calls. Two colours settle it with no search at all.

<figure data-figure="two-colours"></figure>

The same count works for every n. The even numbers leave as many free spots of each colour as there are odd numbers, and the odd numbers use them up in twos. So there must be an even count of odd numbers.

<figure data-figure="which-n"></figure>

That count is odd exactly when n leaves 1 or 2 after dividing by 4. The code tests this first and returns `[-1]`. For every other n up to 20, the search finds an arrangement.

### Why it's correct

Every number goes into two free spots with the right gap, so a full row always follows the rule. A choice is taken back only after every way to go on from it has failed. So if an arrangement exists, the search finds one.

The common slip is to put the copies k spots apart. That leaves only k - 1 numbers between them. The test `one-cell` catches it.

<figure data-figure="too-close"></figure>

### Cost

The number k has 2n - k - 1 pairs, so the choices multiply. That bounds the time at O(n × (2n)! / n!), far too slow if it were ever reached. It isn't reached here: when an arrangement exists, no n up to 20 needs more than 956 calls. That is a measured count, not a proof for larger n.

The row and the depth of the calls take O(n) space.
