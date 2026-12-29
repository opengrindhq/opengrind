## Work out every subarray

A subarray's LCM can come from any mix of its numbers. 3 and 4 give 12, though neither of them is 12. So we can't spot the right subarrays by looking for `k` in the list.

The simplest way is to try them all. For each start and each end, begin with the value 1 and take in the numbers one at a time. To take in a number `x`, use `value × x ÷ gcd(value, x)`. The gcd is the largest number that divides both. Dividing by it stops us counting a shared factor twice.

The picture below does this on the first example. Watch how each longer subarray goes back and reads the same first numbers again.

<figure data-figure="from-scratch"></figure>

This is correct, because no subarray is skipped. But 1,000 numbers have about 500,000 subarrays, and each one can hold hundreds of numbers. That is O(n³) combining steps, each with a gcd that takes O(log k) work. The space is O(1).

An LCM never shrinks as numbers are added, so past `k` it can't come back. The C++, Java and JavaScript versions stop reading a subarray there, before the value gets too large to store.

## Extend each start, and leave early

Two things are wasted here. The first is easy to fix. The subarray that ends one place further has the same numbers plus one. So keep the LCM of the current start, and take in only the new number.

The second waste is walking on when a start has no hope left. The LCM of 6 and 8 is 24. Could a third number bring it back down to 12? The picture below shows why not.

<figure data-figure="shared-multiples"></figure>

An LCM has to be a multiple of every number in its subarray. So the LCM of a longer subarray is always a multiple of the LCM we have now. If the LCM now doesn't divide `k`, then `k` isn't one of its multiples. No longer subarray from this start can reach `k`.

So each step has three outcomes:

- The LCM doesn't divide `k`: leave this start.
- The LCM equals `k`: count it and keep going.
- The LCM divides `k` but is smaller: keep going.

The picture below runs this on the fourth example. Watch the crosses: each one is a subarray we never work out.

<figure data-figure="leave-early"></figure>

### Why it's correct

Every subarray is either worked out or crossed out. A crossed-out one has an LCM that is a multiple of a number that doesn't divide `k`, so it can't be `k`.

Reaching `k` is not a reason to leave. The next number may divide `k` too, and then the LCM stays at `k`. On `nums = [6, 6, 2]` with `k = 6`, stopping at the first match gives 2, but the answer is 5.

Leaving a start doesn't end the search either. In the fourth example the first start fails at the 8, and all four matches come after it.

### Cost

If every number divides `k`, no start is left early. Then all n(n + 1) / 2 subarrays are worked out, about 500,000 for 1,000 numbers. Each takes one gcd, so the time is O(n² log k). We keep only the LCM and the count, so the space is O(1).

Leaving early also keeps the numbers small. An LCM that we extend divides `k`, so it is at most 1,000. The LCM of hundreds of different numbers would not fit in a 64-bit integer.
