## Add every position

The array never ends, but finding one value is easy. Position `p` holds `nums[(p - 1) % n]`: take 1 away because positions start at 1, then the remainder says where in `nums` you are. The hard part is how long a range can be.

The simplest way takes each query on its own. Go from position `L` to position `R` and add up the values.

The picture below does this for the first example. Watch how the same values are read again and again.

<figure data-figure="every-position"></figure>

It is correct, because every position in the range is added once. But one range can hold a billion positions, and there can be 100,000 queries. The time is O(total length of all ranges). Beyond the answers, it needs O(1) space.

## Take one sum from another

Every whole copy of `nums` has the same sum. So a multiplication can add up all the whole copies at once, however many there are.

A range can start in the middle of a copy, though, which makes its ends awkward. So ask an easier question first: what is the sum of positions 1 to `x`? Counting from position 1, whole copies come first. The leftover after them is always the front of `nums`.

There are only `n + 1` sums to know, from no values up to all `n`. Work them all out once. `prefix[k]` is the sum of the first `k` values of `nums`. The picture below fills it in one pass.

<figure data-figure="build"></figure>

Now divide `x` by `n`. The result is the number of whole copies, and the remainder is the length of the leftover. The sum up to `x` is the copies times `prefix[n]`, plus `prefix[remainder]`. The picture below works out every sum the four queries need.

<figure data-figure="up-to"></figure>

A query is then one subtraction: the sum up to `R` minus the sum up to `L - 1`. In the picture below, grey is what comes before the range, and green is what is left.

<figure data-figure="subtract"></figure>

Kept sums like these are called prefix sums, because each one adds up a prefix, the front part of the list.

### Why it's correct

Positions 1 to `R` split into two groups: those before `L`, and those from `L` to `R`. Take away the first group's sum and exactly the range is left. When `L` is 1, the first group is empty and its sum is 0.

### The trap: dividing the range itself

It is tempting to divide the length of the range by `n` and skip the subtraction. The whole copies come out right, but the leftover does not. It depends on where the range starts. The picture below makes this mistake.

<figure data-figure="wrong-leftover"></figure>

### Large sums

A sum can reach 10^9 positions times 10^9, which is 10^18. That fits in a 64-bit integer but not in a 32-bit one. JavaScript's plain numbers are not exact at that size, so its code uses BigInt.

Reduce each answer modulo 1000000007. If you reduce the two sums before subtracting, the difference can be negative, so add the modulus back. Python's `%` already gives a result that is not negative.

### Cost

Building `prefix` reads each value once. Each query is two divisions, two lookups and a subtraction, however long its range is. That is O(n + q) time for `q` queries, and O(n) space.
