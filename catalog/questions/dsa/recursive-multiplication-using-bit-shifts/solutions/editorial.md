## Repeated addition

`m × n` is `n` copies of `m` added together. That needs no multiplication, but `n` can be 100,000,000.

The simplest way is to add one copy at a time. The picture below does this for `m = 7` and `n = 9`.

<figure data-figure="one-at-a-time"></figure>

Each addition uses up a single copy, so there are `n` of them. That is O(n) time and O(1) space. It is correct, but the test `one-by-big` takes 100,000,000 additions. Python runs past the time limit on it. A faster language may finish, but the next approach needs only 27 calls for the same count, plus one that returns 0.

## Double and add

All the copies are equal, so every pair of them is worth the same. Work out `m + m` once, and it stands for every pair. That one addition leaves half as many copies.

If the number of copies is odd, one copy has no partner. Keep it back, and pair up the rest.

The picture below pairs up the same nine copies of 7. Watch the bottom row: only the copies kept back ever need adding.

<figure data-figure="pair-up"></figure>

Both changes are single shifts. `copy << 1` doubles the copy, and `count >> 1` is the number of pairs. The last bit, `count & 1`, says whether a copy is left over.

### The recursion

"Add up `count` copies of `copy`" has turned into the same question with half the count. So let a function call itself for the pairs, then add the copy it kept back. A count of 0 stops the calls, because no copies add up to 0.

The picture below shows every call. On the way down, each call keeps its spare copy and waits. On the way back, each one adds its spare to the answer from the call below.

<figure data-figure="down-and-back"></figure>

This method is called Russian peasant multiplication, or double and add. In binary, 9 is 1001. The two 1 bits are the two calls that kept a copy back, 7 and 56.

### Why it is right

A call splits its copies into pairs and perhaps one spare. The pairs go to the next call as doubled copies, and the spare is added on the way back. No copy is lost or counted twice.

### Keeping the numbers small

The product can reach 10,000,000,000,000,000, so we reduce as we go. Taking 1000000007 away from a number doesn't change its remainder, so we can do it after every doubling and every addition. Both results then stay below 2,000,000,014, which fits in 32 bits.

### The traps

Returning the raw product is right only while it is below 1000000007. The test `both-max` catches it.

Dropping the spare copy is the other common slip. Halving an odd count rounds down, so the extra copy vanishes unless you keep it. On `big-by-one` that returns 0.

### Cost

Each call halves the count, so 100,000,000 copies take only 27 calls, plus the one that returns 0. Each does one doubling and at most one useful addition. That is O(log n) time. The calls wait for each other, so the space is O(log n) too.
