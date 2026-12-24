## Compare every pair

Two numbers can be in one group and still share nothing. In the fourth example, `[4, 15, 6, 10, 7]`, 4 and 15 have no common factor above 1. They are in one group only because 6 is linked to both.

So we need to find the links, and also keep track of the groups they build. The simplest way is to test every pair. Give each number a group of its own. When two numbers share a factor above 1, join their groups.

To store the groups, give each number a **parent**. A number that is its own parent is a **root**, and it stands for its group. To find a number's root, follow parents until they end. To join two groups, point one root at the other.

The picture below tests every pair of the fourth example. Watch the crossed-out cells: those tests found nothing.

<figure data-figure="every-pair"></figure>

At the end, count how many numbers lead to each root. The largest count is the answer.

### Cost

20,000 numbers make about 200 million pairs, and each needs a greatest common divisor. Each linked pair also walks up to two roots, and here those walks can be `n` steps long. With `M` as the largest value, that is O(n² (n + log M)) time at worst. The parents take O(n) space.

## Join through primes

**Two numbers share a factor above 1 exactly when they share a prime.** Any factor above 1 has a prime inside it, and that prime divides both numbers. So we never have to compare numbers with each other.

Make each prime a meeting place. Link every number to each of its primes, and numbers with the same prime meet there. In the picture below, watch what happens when 6 is linked to 3.

<figure data-figure="meet"></figure>

The code needs the primes of each number quickly. First it fills a list with the smallest prime factor of every value up to `M`. This is a **sieve**: for each prime, mark its multiples that no smaller prime has marked. Then it reads off the smallest prime of a number, divides it out, and repeats until 1 is left.

The groups are kept with parents and roots again, now for numbers and primes together. For each prime of a number, find both roots and point the number's root at the prime's. This structure is called **union-find**. The picture below makes the same links, drawn as the code stores them.

<figure data-figure="join"></figure>

Last, find the root of each number in `nums` and count the numbers under each root. Count only numbers from the list. A prime that isn't in it is a meeting place, not a member.

### Why it's correct

If two numbers share a prime, both are joined to it, so they have the same root. That covers every link in the question. The other way round, two numbers meet at a prime only when both have it, so no join puts unlinked numbers together.

### Near misses

Linking each number only to its smallest prime looks like enough. The picture below runs it on `smallest-factor-trap`, which is `[6, 15]`. It returns 1, but the answer is 2, because 6 is never linked to 3.

<figure data-figure="smallest-only"></figure>

Counting how many numbers have each prime, without joining groups, fails too. On `chain-of-four`, `[6, 15, 35, 77]`, no prime is in more than two numbers. It returns 2, but the answer is 4.

The number 1 has no primes, so it is never joined. It still counts as a group of one, as `just-one` checks.

### Cost

The sieve takes O(M log log M) time. No value up to 100,000 has more than six different primes, so there are few joins. While finding a root, the code points each value it passes at its grandparent. This is **path halving**, and it keeps later walks short, close to constant on average. Dividing out the primes takes at most log M steps a number.

Together that is about O(M log log M + n log M) time. The lists of smallest primes and parents take O(M) space.
