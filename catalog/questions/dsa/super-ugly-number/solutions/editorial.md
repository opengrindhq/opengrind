## Test each integer in turn

Checking one integer is easy. The hard part is reaching the next super ugly number, because nothing says how far away it is.

The simplest way is to count upward and test every integer. Divide out every prime in the list. If 1 is left, the integer had no other prime factor, so count it. Stop at number `n`.

The picture below does this on the first example. Look at what happens at 5.

<figure data-figure="each-integer"></figure>

It is correct, because no integer is skipped. But super ugly numbers can be far apart. With only the prime 997, the fourth one is 991,026,973, so this loop runs almost a billion tests to find four numbers.

With `k` primes and an answer of `X`, the time is about O(X k). The space is O(1).

## Compare one product from each prime

We want to step straight from one super ugly number to the next.

Take any super ugly number after 1 and divide it by one of its primes. What is left is a smaller super ugly number. So every number after 1 is an earlier one times a prime from the list. The list can be built from itself.

Give each prime a row: the list times that prime. The list rises, so each row rises. In any row, the smallest product not yet taken is the first one left. So the next number is the smallest of `k` products, one from each row.

The picture below runs it on `n = 8` with the primes 2, 5, 7 and 11. Watch the step where 10 joins: two rows hold it at once.

<figure data-figure="rows"></figure>

In code, each prime has a pointer: the place in the list of the number it multiplies next. This is dynamic programming, since each number is built from earlier ones.

### When two primes make the same number

The number 10 is 2 × 5 and also 5 × 2. Move every pointer that offered it. If only one moves, the other offers 10 again and the list holds it twice. On `n = 7` with the primes 5 and 11, that mistake returns 121, but the answer is 125.

### Cost

Each new number looks at all `k` products, so the time is O(n k). At the limits that is 10 million comparisons. The list, the pointers and the products take O(n + k) space.

## Keep the products in a heap

In the last picture, 11 was compared at every step and never changed until the end. Most products just wait like that. Taking one number changes only the products equal to it.

So keep the `k` products in a heap, which always has its smallest item at the front. The picture below repeats the same example. Each step takes one product out and puts one in.

<figure data-figure="one-out-one-in"></figure>

A tie now shows up as the same number at the front twice in a row. The first time, add it to the list. Every time, move that prime's pointer and put in its next product. That is why the code loops while the front equals the number just added.

This is a k-way merge: `k` sorted rows joined into one list by comparing only their fronts.

### Why nothing is missed

Every later super ugly number is in some row. The heap holds the first product left in each row, and the rest of that row is bigger. So the smallest item in the heap is the smallest product left anywhere.

### Cost

Putting a product in or taking one out costs O(log k), about 7 levels for 100 primes. A number leaves the heap once for each listed prime that divides it. An answer that fits in 32 bits has at most 9 different prime factors, and usually far fewer. So the time is O(n log k). The list, the pointers and the heap take O(n + k) space.
