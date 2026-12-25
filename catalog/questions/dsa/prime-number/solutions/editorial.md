## Try every number in between

Every number above 1 divides evenly by 1 and by itself. A prime has nothing else, so the work is in proving that something isn't there.

The direct way is to test every whole number between 1 and `n`. If one of them divides `n` with nothing left over, `n` is not prime. If none does, it is.

The picture below runs this on 7. Watch the numbers between 1 and 7 get crossed out one by one.

<figure data-figure="every-number"></figure>

The answer is right, because no number is skipped. For 0 and 1 there is nothing to test, so the code returns `false` for them before the loop.

A number that isn't prime ends the search at its first divisor. For 12, that is the very first test. A prime is the slow case: 9973 takes 9971 tests. That is O(n) time and O(1) space. It is fast enough here, with `n` at most 10,000, but nearly all of those tests are wasted.

## Trial division up to the root

A divisor never comes alone. If 2 divides 12, so does 12 ÷ 2 = 6, because 2 × 6 = 12. The picture below lists every divisor of 12 over its partner.

<figure data-figure="partners"></figure>

The two numbers of a pair can't both be larger than the square root of `n`, or their product would be more than `n`. So if `n` has any divisor in between, it has one that is at most the square root. Testing the small numbers is enough.

The loop tests `d` from 2 while `d × d` is at most `n`. The picture below runs it on 29. Watch the numbers close in from both ends: a small number that fails takes a group of large ones with it.

<figure data-figure="close-in"></figure>

Four tests rule out all 27 numbers between 1 and 29. The code never touches the large ones. It stops after 5 because 6 × 6 = 36 is more than 29. Testing small divisors in turn like this is called trial division.

### Why the loop includes the root

The next picture runs the same code on 25. Its only divisor in between is 5, which is its own partner.

<figure data-figure="find-divisor"></figure>

The last number tested is the one that counts. A loop that runs only while `d × d < n` stops before 5 and calls 25 prime. The smallest input that shows this mistake is 4: the loop never runs, and the answer comes out `true`.

### Why nothing is missed

Suppose the loop ends without finding a divisor. Then no number from 2 up to the square root divides `n`. A larger divisor below `n` would need a partner in that range, and there is none. So `n` is prime.

The code works out `remainder` as `n - d * partner`, to match the pictures. Most people write `n % d`, which is the same number.

### Cost

The loop runs at most about √n times, with a few steps of arithmetic each time. That is O(√n) time. For 9973 it is 98 tests, not 9971. Only a few numbers are stored, so it is O(1) space.
