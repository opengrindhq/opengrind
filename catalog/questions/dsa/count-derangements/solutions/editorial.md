## Enumerate every arrangement

Checking one arrangement is easy: look for an item in its own place. The trouble is how many arrangements there are.

The simplest way is to try them all. The picture below does this for 4 items, with a column for each place item 4 can take. Watch how many are left in each column.

<figure data-figure="every-arrangement"></figure>

This is correct, because every arrangement is checked once. But there are `n!` of them, and each check reads `n` places, so the time is O(n! · n). Twelve items already have 479 million arrangements. Only one is held at a time, so the space is O(n).

## Recurse without remembering

The first three columns each had 3 green arrangements. To see why, build the arrangements of 4 items from those of 3. Item 4 takes a place, and the item it pushes out moves to the new last place.

The picture below does this to every arrangement of 3 items. Watch which ones may start with an item in its own place.

<figure data-figure="put-four-in"></figure>

So there are two ways to get an arrangement of `k` items that counts. Item `k` can take any of `k - 1` places, and for each place:

- **No item was in its own place.** That is the count for `k - 1` items.
- **Only the pushed-out item was in its own place.** The other `k - 2` items were not, so that is the count for `k - 2` items.

Write `D(k)` for the count for `k` items. Then `D(k) = (k - 1) × (D(k - 1) + D(k - 2))`. One item can't leave its place, so `D(1) = 0`. No items have one arrangement, the empty one, and nothing in it is in its own place. So `D(0) = 1`.

A rule like this, which builds a count from smaller ones, is called a recurrence. The next picture runs it as it reads, for 4 items. Watch the orange box.

<figure data-figure="all-calls"></figure>

It is correct, and far better than trying every arrangement. But the same sizes are asked again and again. The calls grow like the Fibonacci numbers, about 1.618ⁿ, so 50 items are out of reach. The calls nest `n` deep, which is O(n) space.

## Build up from the smallest sizes

Each size needs only the two sizes just below it. So start from sizes 0 and 1 and work upwards, keeping two counts. This is dynamic programming: each answer is built once, from smaller answers.

The picture below goes up to 7 items. Watch blue and orange make each new count.

<figure data-figure="two-counts"></figure>

### Why it is correct

Take item `k` out of any arrangement that counts, and put the item in the last place back where `k` was. That leads to exactly one smaller arrangement, of one of the two kinds. So none is missed, and none is counted twice.

Sizes 0 and 1 are right, so every later size is right. For `n = 1` the loop never runs, and the answer is 0.

### Two slips

- **Starting with `D(0) = 0`.** Every later count is then 0. `n = 2` catches it.
- **Replacing `prev1` before `prev2` has taken its old value.** For 4 items that gives 24, not 9.

### The remainder, and a shortcut that fails

Take the remainder after every step. Sums and products keep the right remainder, so the last one is right. The numbers stay small too: every product is under 10¹³, which fits in 64 bits. It doesn't fit in 32, so use a 64-bit type in C++ and Java.

There is also a shortcut: the count is `n! / e`, rounded. The picture below tests it.

<figure data-figure="past-the-modulus"></figure>

The shortcut forgets the remainder, and adding it only helps for a while. Past 18 items the floating-point value has lost its last digits. Past 170 items, `n!` doesn't fit in one at all.

### Cost

One loop does `n - 1` short steps, so the time is O(n). It keeps two counts, so the space is O(1).
