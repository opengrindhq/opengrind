## Walk up x in steps of five

A factorial soon has too many digits to write down. So count its zeroes without working it out.

Each zero at the end is a 10, which is one 2 times one 5. The numbers from 1 to `x` bring far more 2s than 5s, so the 5s decide. The picture below counts the 5s in `25!`.

<figure data-figure="count-fives"></figure>

Now let `x` grow from 0. The numbers between two multiples of 5 bring no 5, so they never change the count. Go from one multiple of 5 to the next and add the 5s it brings. Stop when the count reaches `k` or goes past it.

The picture below does this on the fourth example, where `k` is 6. Watch what happens at 25.

<figure data-figure="walk"></figure>

Two facts decide the answer:

- A count that is reached is shared by five values of `x` in a row: a multiple of 5 and the four numbers after it. So the answer is 5.
- A count that is jumped over belongs to no `x`. So the answer is 0.

No other answer is possible, because the count never goes down and so never returns to a value it left.

The walk takes at most `k` steps, one for each multiple of 5. Most of them need a single division by 5, so this is O(k) time and O(1) space. With `k` at a billion that is about 800 million steps, which is too slow.

## Binary search for the first x with k zeroes

The walk visits every multiple of 5 to find one place: the first `x` with at least `k` zeroes. We can find that place without visiting the rest.

First, get the count for any `x` directly. Divide `x` by 5, rounded down: that is how many multiples of 5 there are up to `x`. Divide the result by 5 again for the multiples of 25, which bring one more each. Keep going until nothing is left, and add up the results. For 25 that is 5 + 1 = 6. This sum is known as Legendre's formula.

Second, use the order. Multiplying by more numbers never removes a zero, so the count never goes down as `x` grows. One try in the middle settles a whole side:

- If `mid` has fewer than `k` zeroes, so does every smaller `x`. Move `lo` to `mid + 1`.
- If `mid` has at least `k`, every later `x` comes too late to be the first. Move `hi` onto `mid`, which may be the first.

Start with `lo` at 0 and `hi` at `5 × k`. There are `k` multiples of 5 up to `5 × k`, so its factorial ends in at least `k` zeroes.

The picture below runs this on the same example. Each column is as tall as the zero count of one `x`.

<figure data-figure="search"></figure>

Cutting the range in half at each try is called binary search.

### Why the last check matters

The search finds the first `x` with at least `k` zeroes. It may have more. For `k = 11` the search ends on 50, and `50!` ends in 12 zeroes. So count once more at the end: return 5 if the count is exactly `k`, and 0 if not.

### A trap

Dividing by 5 only once misses the extra 5 in 25, 50 and so on. That count climbs by one each time and never skips a value. On `gap-at-seventeen` it returns 5, but the answer is 0: `70!` ends in 16 zeroes and `75!` in 18.

### Cost

The range starts with about `5 × k` values and halves at each try, so there are O(log k) tries. Each try divides by 5 until nothing is left, which is O(log k) divisions. That is O(log² k) time. For a billion, it is about 33 tries of at most 14 divisions. Only a few numbers are kept, so space is O(1).

In C++ and Java, `5 × k` can reach 5 billion, which doesn't fit in 32 bits. Use a 64-bit type for `lo`, `hi` and `mid`.
