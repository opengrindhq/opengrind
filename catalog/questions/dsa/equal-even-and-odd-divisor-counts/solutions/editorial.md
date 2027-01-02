## Find the divisors in pairs

Counting two small groups is easy. The hard part is that a number can be as large as 10⁹, and there can be 100,000 of them.

The plainest method tests every number from 1 up to `N`. We can stop much sooner. If `low` divides `N`, then `N ÷ low` divides it too. We'll call that second divisor its partner.

Two partners multiply to `N`, so they can't both be above the square root of `N`. Testing `low` from 1 up to the root therefore finds every divisor, either as `low` or as a partner. A root that divides `N` is its own partner, so it is added once.

The picture below walks the third example. Each test that succeeds writes the partner in the grid and sends both divisors to their groups.

<figure data-figure="in-pairs"></figure>

12 ends with four even divisors and two odd ones. 18 ends with three of each.

The loop must include the root. On `numbers = [4]`, stopping before 2 finds only 1 and 4, one odd and one even. That returns `true`, but the answer is `false`.

### Cost

One number takes up to √M tests, where M is the largest value, so the list takes O(n√M) time. With 100,000 numbers near 10⁹, that is about 3 billion tests, which is too slow. The answers take O(n) space. The groups stay small: no number up to 10⁹ has more than 1,344 divisors.

## Check the factors of two

Look at where the even divisors come from. Take any even divisor and halve it until it is odd. What is left is an odd divisor of `N`. So every even divisor is an odd one, doubled once or more.

Turn that around. Write the odd divisors in a row, then double the whole row. Keep doubling while the results still divide `N`. The picture below does this for 18 and for 12.

<figure data-figure="doublings"></figure>

Each row of even divisors is exactly as long as the odd row. So the two groups match when one doubling fits, and only then.

How many doublings fit is the number of times 2 divides `N`. One fits when `N` is divisible by 2. A second fits when `N` is divisible by 4. So the whole question is two remainders: `N % 2` must be 0, and `N % 4` must not be.

The picture below runs this on the first example. The upper grid is there for you, and the code works out only the lower one. It never lists a divisor.

<figure data-figure="two-checks"></figure>

### Why it's correct

Every number has at least one odd divisor, 1, so the odd row is never empty. With no doubling, there are no even divisors, and the counts differ. With two or more, there are at least twice as many even divisors as odd ones. Only one doubling makes them equal.

Both checks are needed. Returning `true` for every even number fails on `numbers = [4]`, which has two even divisors and one odd. Checking only that 4 doesn't divide the number fails on `numbers = [1]`, which has no even divisor at all.

### Cost

Each number takes two remainders, however large it is, so the list takes O(n) time. The answers take O(n) space, and nothing else grows with the input.
