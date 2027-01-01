## Try one set after another

Every number has to share a factor with the sum, but the sum depends on every number. Change one of them and all the others must be checked again.

Testing one list is easy, though. Add it up, then take the gcd of each number with the sum. No gcd may be 1. The gcd of the whole list must be 1.

Two sizes need no search at all. With one number, the gcd rule forces the list `[1]`, and 1 shares nothing with its sum. With two numbers `a` and `b`, any factor shared by `a` and `a + b` also divides `b`. So the sum rule breaks the gcd rule, and the answer is `[-1]`.

For the rest, test sets in order until one passes. The picture below does this for `n = 4`. Watch for a red 1, a number that shares nothing with the sum.

<figure data-figure="try-each"></figure>

This is correct, because no set is skipped. Small sizes are found fast, but look at the numbers 5 and 7 in the picture. A prime shares a factor with the sum only when it divides the sum.

For `n = 20` the first sets hold 2, 3, 5, 7, 11, 13, 17 and 19. The sum would have to be a multiple of all eight, so at least 9,699,690. It never gets near that. The sets to go through are every way to choose `n` numbers out of nearly 60000, and testing each takes O(n) gcds. The space is O(n).

## Pin the sum with 2 and 3

The awkward primes are the trouble, so leave them out. Aim for a sum that is a multiple of 6. Both 2 and 3 divide it, so every multiple of 2 or 3 shares a factor with it.

Now the numbers no longer depend on each other. Take 2 and 3 first, which makes the gcd of the whole list 1. Then take the next multiples of 2 or 3 until there are `n` numbers.

<figure data-figure="build-list"></figure>

The list is the right length, but its sum may not be a multiple of 6. One swap fixes that: put an unused multiple in, take one number out.

Which one comes out? Look at remainders after dividing by 6. If the sum with the new number leaves `r`, taking out a number that also leaves `r` gives a multiple of 6. So keep one number for each remainder, and look up `r`.

<figure data-figure="fix-sum"></figure>

### Why a swap is always there

A multiple of 2 or 3 leaves 0, 2, 3 or 4, never 1 or 5. From `n = 6` on, the list holds 4, 6, 8 and 9, one for each of those remainders. Whatever the sum leaves, some unused number with one of these remainders needs another of them. For `n = 4` and `n = 5`, the unused 9 works.

Near the top there are few unused numbers, but the limit fits exactly. Up to 60000 there are 30,000 even numbers and 10,000 odd multiples of 3. That is 40,000, the largest `n`, and their sum is already a multiple of 6. For 39,999 only 60000 is left out, so the sum is still fine.

Swapping in the next multiple without checking is the near miss. For `n = 4` it gives 2, 3, 4, 8 with sum 17, and 2 shares nothing with 17.

### Three numbers

For `n = 3` this plan can't work. 2 + 3 is 5, and the third number would have to leave 1, which no multiple of 2 or 3 does. So use `[2, 3, 25]`. Its sum is 30, and 25 shares 5 with it.

### Cost

Filling the list takes one pass over at most 60,000 numbers. The swap needs one pass to fill six boxes, then tries the unused numbers in order. So the time is O(n), and the list itself takes O(n) space.
