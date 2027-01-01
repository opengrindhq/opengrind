## Try every pairing of the differences

Only the positions where the strings differ need to change. But every operation flips two positions at once, so you can't fix one difference alone.

The count of differences goes up by two, down by two, or stays the same. It can never change by one. So an odd count can't reach zero, and the answer is -1. An even count can always be cleared, two at a time.

There are two ways to clear a pair:

- **One far flip** costs `x`, however far apart they are.
- **A run of neighbour flips** walks from one to the other. Every position in between is flipped twice, so it ends unchanged. The cost is the distance between them.

So a pair costs the smaller of `x` and its distance. What we don't know is who pairs with whom. The simplest way is to take the first difference, try every partner, and pair up the rest the same way.

The picture below does this on the first example, where positions 0 to 3 all differ. Each line of the tree is one choice of partner.

<figure data-figure="pairings"></figure>

It is correct, because no pairing is skipped. But with `n` differences the first has `n - 1` partners, the next has `n - 3`, and so on. That product is written `(n - 1)!!`, so the time is O((n - 1)!!). Twenty differences already make over 650 million pairings. The space is O(n²), for the shrinking list each call keeps.

## Take savings off a bill

Most of those pairings can't win. Look at two runs of neighbour flips that overlap. They both flip the same two neighbours, and the second flip undoes the first. The picture below leaves the shared stretch out: the same differences are cleared for less.

<figure data-figure="overlap"></figure>

A run never needs to pass over a difference that a far flip clears, either. Stop the run there, and let the far flip take the run's old end instead. The far flip still costs `x`, and the run got shorter.

So a run only ever joins a difference to the one just before it. Everything else is cleared by far flips, and those don't care about distance.

Now start from a bill: every pair cleared by a far flip, so `x` for every two differences. Joining two neighbouring differences costs their gap instead. That takes `x - gap` off the bill, when the gap is smaller than `x`.

Which gaps should we join? Two gaps side by side share a difference, so we can't use both. Walk the differences in order and let `saving[j]` be the most we can save with the first `j` of them. The newest one has two choices:

- **Skip it.** The saving stays at `saving[j - 1]`.
- **Join it to the one before.** Both are used up, so the saving is `saving[j - 2]` plus what this gap saves.

Keep the larger. Building each answer from smaller ones already worked out is called dynamic programming.

The picture below runs this on the last example, with `x = 4`. Watch the second step. The gap from 3 to 4 saves more than the gap from 0 to 3, so box 3 drops the earlier join.

<figure data-figure="refunds"></figure>

The gaps that stay joined are 3 to 4 and 7 to 8, for 1 each. Positions 0 and 12 share one far flip for 4. That makes 6.

### Why the skipped ones are always paid for

The number of differences is even, and each join uses up two. So an even number is left over, and far flips clear them two at a time. The bill already holds `x` for each of those pairs.

### The near misses

Pairing the differences in fixed twos feels natural, but it can split two close ones. On the test `nested-trap` the differences are at 0, 10, 11 and 21, with `x = 5`. Fixed twos cost 5 + 5 = 10. Joining 10 with 11 and far-flipping the other two costs 6.

Adding a join to `saving[j - 1]` is the other slip. It can use one difference in two joins. On `all-flip-pairs` that returns -497, where the answer is 2.

### Cost

Finding the differences is one pass over the strings, and each difference then takes constant work. That is O(n) time. The lists of differences and savings take O(n) space.
