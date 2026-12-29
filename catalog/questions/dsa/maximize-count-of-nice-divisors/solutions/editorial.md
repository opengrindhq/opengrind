## Fill in the best count for every budget

There is no list of numbers to search. We may use any primes we like, and there is no limit on how large `n` gets. So first ask what the count depends on.

Take one number that uses 7 prime factors: 288, which is five 2s and two 3s. The picture below lays out all its divisors, then rules out the ones that aren't nice.

<figure data-figure="powers"></figure>

A nice divisor must use at least one of each prime. So a prime with power 5 gives 5 choices, not 6. The choices multiply, and which primes we picked never mattered. The count is the product of the powers.

That leaves a smaller question: split a budget of prime factors into powers with the largest product. The simplest way is to try every power for the first prime. The other primes then share a smaller budget. If we solve the budgets from small to big, that answer is already stored. This is dynamic programming.

The picture below goes up to 7. Each row of the large grid is worked out above it, a power times the best for what is left. Watch the green cells: from budget 5 on, one prime alone is never best.

<figure data-figure="budgets"></figure>

Every split has some first power, and each row tries them all, so nothing is missed. The code fills the whole budget. That is safe, because one more factor can always raise a power.

It must compare the true counts and take the remainder only at the end. A larger count can have a smaller remainder. The true counts get long: from a budget of 120 on, they no longer fit in 64 bits. Python, Java and JavaScript can hold them, but the C++ version is only right below that.

A budget of `k` tries up to `k` powers, so this is O(k²) time and O(k) space. With `k` at a billion, it would never finish.

## Give one prime after another the power three

Look at the table again. For every budget of 3 or more, a first power of 3 is among the best, except for 4. The reason is one sum. Split a power `p` into 3 and `p - 3`. The product goes from `p` to `3 × (p - 3)`, which is larger whenever `p` is 5 or more.

So never keep a power of 5 or more. The picture below starts with one prime holding all 22 factors and splits off a 3 each time.

<figure data-figure="hand-out"></figure>

### Why nothing beats it

- A power of 5 or more gains from a split, so the best answer has none.
- A power of 1 multiplies the count by 1. Adding that factor to another prime's power gives more.
- A 4 is worth two 2s, and three 2s make 8 while two 3s make 9.

Only 3s are left, with at most two 2s, which count the same as one 4. A choice that always takes the best next piece like this is called greedy.

Stopping at 4 matters. One more split leaves 3 and 1, and the test `four-factors-trap` then returns 3 instead of 4.

Each pass spends 3 factors, so this is O(k) time and O(1) space. For a billion factors that is still 333 million passes.

## Groups of three, multiplied by fast power

Every pass did the same thing, so count the passes with one division by 3. What is left over decides the end:

- **Nothing left over:** every prime gets the power 3.
- **One left over:** put it with one of the 3s to make a 4.
- **Two left over:** one more prime gets the power 2.

Now we need 3 multiplied by itself many times. Equal copies make equal pairs, so work out one square and use it for every pair. That halves the copies in one round. A copy with no partner goes into `result` first. This is fast exponentiation, or repeated squaring.

The picture below does it for 22 factors.

<figure data-figure="pair-up"></figure>

The answer is 2916, the same as before. Six passes became three rounds, and a billion factors take only 29.

Taking the remainder at every step is safe here, because nothing is compared any more. In C++ and Java each product needs 64 bits, and JavaScript needs BigInt.

Budgets of 1, 2 and 3 return at once. A budget of 1 needs it: one factor is left over, and there is no 3 to put it with.

### Cost

Each round halves the copies left, so this is O(log k) time. Only a few numbers are kept, so it is O(1) space.
