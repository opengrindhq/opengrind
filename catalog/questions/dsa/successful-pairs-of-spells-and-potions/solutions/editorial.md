## Check every pair

Every spell needs its own count, and the potions come in no order. So we can't tell where a spell's successes are without looking.

The simplest way is to look at everything. Multiply each spell by each potion, and count the products that are at least `success`.

The picture below fills in every product for the second example. Each spell has its own row, and its count is the number of green boxes.

<figure data-figure="every-product"></figure>

This is correct, because no pair is skipped. But 100,000 spells and 100,000 potions make 10 billion products. For `n` spells and `m` potions that is O(n·m) time. Beyond the answer it needs O(1) space.

The waste is in each row. Once we know 10 × 3 reaches the target, we shouldn't have to test 10 × 7 or 10 × 9.

## Sort the potions and search for the first success

Take one spell. If a potion works with it, every stronger potion works too, because the product only gets larger.

So sort the potions from weakest to strongest. Now the ones that work are together at the end of the list. We don't need to count them one by one. We only need the place where they begin.

The picture below shows this on the fourth example, with `success = 30`. Watch where the blue potions sit in each row.

<figure data-figure="tail"></figure>

Each spell has its own tail, but one sorted list serves them all. If the tail begins at place `lo` and there are `m` potions, the count is `m - lo`.

To find that place, test the middle potion.

- If its product reaches the target, the tail begins there or earlier.
- If not, the tail begins later.

Either way, about half the places are gone. Repeating this until one place is left is called binary search.

The picture below runs it for each spell in turn. The lower row holds every place where the tail could still begin.

<figure data-figure="search"></figure>

Eight looks were enough for all three spells. Checking every pair would take 18 products.

### Why it's correct

Everything before `lo` is known to fail, and everything from `hi` on is known to work. A middle potion that works may be the first one, so `hi` stops on it. One that fails can't be, so `lo` moves past it.

When the two meet, no potion is unknown. The tail begins right there.

`hi` starts at `m`, one past the last potion, because a spell may have no success at all. Then `lo` ends at `m`, and the count is 0. If `hi` started at the last index, that spell would be given one potion. The test `single-miss` catches this.

### Three traps

**An exact product.** A product equal to `success` counts, so the test is `>=`, not `>`. On `trap-strict`, spell 2 and potion 8 give exactly 16, and `>` returns 0 instead of 1.

**Dividing and rounding down.** You could divide `success` by the spell, and look for a potion at least that strong. But with `success = 20` and spell 8, rounding down gives 2, and 8 × 2 is only 16. The test `typical-mix` catches it. Comparing products avoids rounding.

**A product that doesn't fit.** Two strengths of 100,000 multiply to 10^10, which is too large for a 32-bit integer. In C++ and Java, multiply as 64-bit numbers. The test `value-limits-pair` checks this.

### Cost

Sorting takes O(m log m) time. Each of the `n` searches takes O(log m), which is at most 17 looks for 100,000 potions. The total is O((n + m) log m) time. The sorted copy takes O(m) space.
