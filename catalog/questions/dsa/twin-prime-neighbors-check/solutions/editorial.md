## Strike out once, then look up both neighbours

Each query asks about two numbers, the one just below it and the one just above it. The hard part is knowing whether those two are prime.

### Start with the plain way

Test both neighbours of every query on their own. Divide a number by 2, then 3, and so on, up to its square root. If none divides it evenly, it is prime. If it does split into two factors, the smaller one is at most the root, so we can stop there.

A prime near a million takes about 1,000 divisions. A thousand queries have 2,000 neighbours, so that is about 2 million divisions at worst. This is correct, and fast enough here. But each query starts from nothing, even when it asks about a number we have already tested.

### Work it out once

Which numbers are prime doesn't depend on the query. So find them all once, and each query becomes two lookups.

We don't test the numbers one by one. Keep a flag for each number, and start with all of them as prime. Strike out 0 and 1 by hand. Then walk up from 2. A number still standing is prime, so strike out its later multiples.

The picture below does this for the first example. Watch why 1 must go by hand, and where 3 starts.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes. Now each query reads two flags. Watch the query 2, where 1 decides the answer.

<figure data-figure="two-lookups"></figure>

### Why it's correct

Only 0, 1 and multiples of a smaller prime are struck out, so no prime is lost. Every other number that isn't prime has a prime factor no larger than its square root. That prime strikes it out.

This also says where to start and stop. A later multiple of `i` below `i × i` has a smaller prime factor, so it is gone already. Once `i × i` is past the last flag, nothing is left to strike.

### Where it goes wrong

**Leaving 1 as prime.** No prime divides 1, so no strike ever reaches it. The picture below runs that mistake on the queries 2 and 4.

<figure data-figure="one-left-green"></figure>

**Stopping the flags at the largest query.** The largest query needs the number above it too. In the second example that query is 12. Its neighbour 11 is prime, so the code goes on to read a flag for 13, which isn't there.

### Cost

Let M be the largest query plus one. A prime `p` strikes out at most M / `p` numbers. Added up over all the primes, that is O(M log log M) time, close to a single pass. The T queries add O(T). The flags take O(M) space.

For M near a million that is about 2.1 million strikes, no fewer than the plain way's divisions at worst. So at these limits we save little. The gain is that every further query costs two lookups, not up to 2,000 divisions. With a million queries, the strikes stay the same.
