## Play the moves with the least value

Every move makes the list one shorter. But there are many moves to choose from, and a bad one leaves a zero that never goes away.

One way is to try every order of moves. It is always right, but even a dozen values have far too many orders.

So look at what stops the list from shrinking. It stops when fewer than two values above zero are left. Everything else in it is a zero. The aim is to make as few zeros as we can.

One fact helps. Dividing a smaller value by a larger one changes nothing: `6 % 18` is 6. So the least value can drop any larger value and stay in the list. No zero is made.

The picture below plays the first example. Watch the 6 on the right clear the 18 and the 12 before two 6s have to meet.

<figure data-figure="clear-larger"></figure>

Three copies of 6 cost one zero and left one 6, so the list ends with 2 values.

Now change the list so that 6 doesn't divide every value. A remainder is always less than the number we divide by. So a value that 6 doesn't divide gives us a new least value, with no copy to collide with. The next picture shows what it does.

<figure data-figure="smaller-value"></figure>

### Cost

There are at most `n - 1` moves, and each one looks through the list for a partner. That is O(n²) time, and O(n) space for the list. With 100,000 values it is about 5 billion looks, which is too slow.

## Check the least value against the rest

The moves always end in one of two ways, and we can tell which without making any. Let `m` be the least value.

- **Some value is not a multiple of `m`.** Its remainder is less than everything else, so it clears the whole list. The answer is 1.
- **Every value is a multiple of `m`.** The larger ones are cleared for free. The copies of `m` pair up, and each pair leaves one zero. With `c` copies, the answer is half of `c`, rounded up.

So one pass is enough: divide each value by `m`, and count the copies. The picture below runs it on the first example. A crossed-out value costs nothing.

<figure data-figure="count-copies"></figure>

On the second list, the pass stops as soon as a value leaves a remainder.

<figure data-figure="stop-early"></figure>

### Why no order does better

In the first case the answer is 1, and no list can end with fewer.

In the second case, the remainder of two multiples of `m` is again a multiple of `m`. So the only value below `m` that can appear is zero. A move that takes a copy of `m` therefore gives back `m` or leaves a zero. Each zero uses up at most two copies, so `c` copies always leave at least half of `c` values.

Round that half up, not down. On `[3, 9, 6]` there is one copy of 3, and rounding down returns 0. The 3 is still there, so the answer is 1.

### Cost

Finding the least value is one pass, and checking the rest is another. That is O(n) time. Only the least value and a count are stored, so it is O(1) space.
