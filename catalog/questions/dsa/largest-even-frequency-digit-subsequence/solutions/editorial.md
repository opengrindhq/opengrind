## Fix the length, then build greedily

A large digit looks worth taking, but the digits we pass over to reach it are gone for good.

The direct way tries every set of deletions and keeps the largest valid number. Each digit stays or goes, so `n` digits give 2ⁿ choices. For 40 digits that is already a trillion.

A tempting shortcut takes the largest digit it can at each place. The picture below runs it on `3131313`.

<figure data-figure="largest-each-time"></figure>

No valid number starts with 0, so **the longer number is always larger.** That splits the work in two: first find the greatest length, then the best order.

### The length

The first digit decides what we can use, because everything in front of it is lost. So try each digit from 9 down to 1 as the first, at its leftmost copy. The picture below tries both first digits of `1122`.

<figure data-figure="first-digit"></figure>

For one first digit, the greatest length is a count:

- Every other digit keeps the largest even number of copies in the rest.
- The first digit has one copy taken, so it needs an odd number more. If the rest has none, it can't come first.

Keep the first digit that gives the greatest length. On a tie, keep the larger one. If no digit can come first, the answer is 0.

### The order

Now we know how many copies of each digit are needed. Only their order is open, and an earlier place counts more than all the later ones.

So fill the places from the left. For each place, try the digits from 9 down, each at its leftmost copy after the last one taken. Take the first one that leaves enough copies of every digit still needed. The picture below fills `7272727`. Watch the third place, where 7 comes too soon.

<figure data-figure="fill"></figure>

Taking the best digit that is safe right now, and never going back, is called a greedy choice.

### Why it is correct

If the rest holds enough copies of every digit still needed, we can always finish: keep those copies, and delete the others. If one digit falls short, no order can fix it. So the check never refuses a good digit or takes a bad one.

The leftmost copy leaves the longest rest, so a later copy can't help. And two numbers of the same length are decided at the first place where they differ. A smaller digit there loses, whatever follows.

Two slips are easy to make:

- **Starting with the largest digit without counting.** On `1122` that gives 22.
- **Letting 0 come first.** On `00` the answer is 0, not 00. Later in the number, a 0 is like any other digit: `2002` stays whole.

### Cost

Before filling, store where each digit appears, and how many copies of it stand after each position. There are only ten digits, so this takes O(n) time and space.

Each place tries at most ten digits. One try finds the leftmost copy with a binary search, then checks ten counts. So filling takes O(n log n) time, and that is the total. The space is O(n).
