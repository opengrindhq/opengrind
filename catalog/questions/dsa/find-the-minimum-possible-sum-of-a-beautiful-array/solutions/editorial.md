## Take the smallest values, skipping partners

Small numbers give a small sum, but some small numbers can't be together. With a target of 6, taking 1 rules out 5, and taking 2 rules out 4.

Call the number that makes the target with `value` its partner: `partner = target - value`. Go up from 1. Keep a number if its partner isn't already kept, and skip it otherwise. Stop when `n` numbers are kept.

The picture below walks the first example, with `n = 5` and a target of 6. Watch what blocks 4 and 5.

<figure data-figure="walk"></figure>

The sum is the smallest possible. A skipped number is always larger than the partner that blocks it, so swapping the two never helps.

Taking the smallest choice that still works, and never undoing it, is called a greedy approach.

### Cost

The walk visits `n` numbers, plus at most half of the target that it skips. That is O(n + target) time. The set of kept numbers takes O(n) space. With `n` at a billion, both are far too much.

## Half the target, then from the target

The walk kept 1 to 3, skipped 4 and 5, then kept everything from 6 on. That shape is the same for every target, so we can work out the sum without walking.

Write the numbers below the target in columns, each with its partner under it. A column adds up to the target, so it can give only one number. The cheapest choice is the smaller one. When the target is even, the middle number has only itself, so it is free to take.

So there are `target // 2` small numbers to take: the target divided by 2, rounded down. If we need more, the numbers from the target up have no positive partner. The next ones are `target`, `target + 1`, and so on.

The picture below works out the first example, one line of the code at a time.

<figure data-figure="take-pairs"></figure>

Both parts are a run of numbers that rise by 1, which is called an arithmetic series. `sum_from` adds `count` such numbers, starting at `first`:

- Each number has `first` in it. That makes `count × first`.
- On top come the extras 0, 1, up to `count - 1`. The first and last extra make `count - 1`, and so does each pair moving in. So the extras add up to `count × (count - 1) ÷ 2`.

Sometimes the small numbers are enough on their own. The second example needs 4 numbers, and there are 5 to choose from. That is why `low` is the lesser of `n` and `target // 2`.

<figure data-figure="few-entries"></figure>

### Why it's correct

Two different numbers up to half of the target make less than the target. A number from the target up makes more than the target with any other. So nothing we take can clash.

Nothing cheaper exists either. Below the target, each column gives one number at most, and we took the smaller. Past that, we took the smallest numbers left.

### The middle number

It is tempting to leave out exactly half of an even target, since 2 + 2 = 4. But that needs two entries of 2, and every entry is different. The picture shows the mistake with `n = 2` and a target of 4.

<figure data-figure="half-left-out"></figure>

### Cost

There are a few multiplications and no loop, so this is O(1) time and O(1) space.

The full sum can pass 10^17. In C++ and Java, work it out in 64-bit integers and take the remainder at the end. In JavaScript, use `BigInt`, since ordinary numbers lose exact digits at that size.
