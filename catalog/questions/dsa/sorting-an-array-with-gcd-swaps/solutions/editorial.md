## Group by testing every pair

A value may need to stand where a value it can't swap with is now. So one position can't be judged by its two values alone.

The tempting shortcut does exactly that. At each position, it asks whether the value there can swap directly with the value that belongs there. The picture below runs it on the third example, `[10, 15, 9, 4]`.

<figure data-figure="direct-only"></figure>

It gives up on 9 and 10, which share no divisor above 1. But 15 shares 3 with the 9 and 5 with the 10. Watch what it can do for them.

<figure data-figure="go-between"></figure>

The two changed places, and nothing else moved. A longer chain works the same way, one go-between at a time. So call two values linked when they may swap, and put values joined by a chain of links in one **group**. **Any two values of a group can change places, so a group can take any order among its positions.** The swaps themselves no longer matter, only the groups.

The simplest way to find the groups is to test every pair. Number each value's group by its position. When a pair shares a divisor above 1, give both groups one number. The picture runs this on the fourth example, `[21, 5, 4, 25, 14]`. Watch the last join: it renumbers a whole group.

<figure data-figure="every-pair"></figure>

Then compare each position's group with the group of the value that belongs there. If they differ anywhere, the answer is `false`.

### Cost

With 30,000 values there are about 450 million pairs, and each needs a greatest common divisor. That is O(n² log m) time, where `m` is the largest value. The group numbers take O(n) space.

## Group by shared primes

**Two values share a divisor above 1 exactly when they share a prime.** Any divisor above 1 has a prime inside it. So we never need to compare values. Link each value to its own primes, and values that share one meet there.

<figure data-figure="meet"></figure>

Now 14 is the go-between for 4 and 21, and no pair was tested.

The code needs a value's primes quickly. First it stores the smallest prime factor of every number up to `m`. This is a **sieve**: each prime marks its multiples that no smaller prime has marked. Then it reads off a value's smallest prime, divides it out, and repeats until 1 is left.

It stores groups of primes only, in a structure called **union-find**. Each prime has a **parent**, at first itself. A prime that is its own parent is a **root**, and it stands for its group. When a value has a second prime, point that prime's root at the root of its smallest prime.

<figure data-figure="join"></figure>

A value belongs to the group of its smallest prime, since all its primes are joined. So the last pass finds two roots at each position.

<figure data-figure="check"></figure>

### Why it's correct

If every position's two values share a group, each group already holds exactly the positions its values need. It can take any order there, so it can take the sorted one.

If one position fails, its value and the one that belongs there are in different groups. A swap always stays inside one group, so that position never changes group. The right value can't arrive.

Two near misses are easy to write. Joining a value only to its smallest prime never ties 2 to 5 through 10, or 5 to 3 through 15. So 9 and 10 stay apart, and `example-3` returns `false`, but the answer is `true`. Pointing the prime itself, and not its root, leaves the rest of its group behind. That fails on `example-3` too.

### Cost

The sieve takes O(m log log m) time. Splitting a value takes at most log m divisions. Finding a root also points each prime it passes nearer the root, so later walks stay short. Sorting takes O(n log n).

Together that is O(n log n + n log m + m log log m) time. The smallest primes, the parents and the sorted copy take O(n + m) space.
