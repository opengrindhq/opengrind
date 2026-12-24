## Try every set of pairs

Two pairs that overlap can't both be in the chain. But it's hard to see which of them to leave out.

The simplest way is to try every set of pairs. Sort the pairs by right number first, because a chain always runs in that order. Then a set is a chain when each pair starts after the one before it ends. Keep the size of the largest set that passes.

The picture below runs this on three pairs, each drawn as a bar. Watch the second pair: it starts exactly where the first one ends, and that is not allowed.

<figure data-figure="every-set"></figure>

It is correct, because no set is skipped. But three pairs already make 7 sets, and each further pair more than doubles the number. Checking a set takes up to `n` steps, so this is O(2ⁿ · n) time and O(n) space. It only works for a handful of pairs.

## Longest chain ending at each pair

Many of those sets share the same beginning. We can work out each beginning once and reuse it.

Ask a smaller question for each pair: how long is the longest chain that ends with it? The pair before it must end before it starts. So take the longest chain among the pairs that do, and add one. If there are none, the chain is 1.

Going in order of right number means those earlier chains are already known. The picture below runs this on the fourth example. Only bars that end inside the green part can come before the blue one.

<figure data-figure="chain"></figure>

Storing the answers to smaller questions like this is called dynamic programming. It compares each pair with every earlier one, so 1000 pairs take about 500,000 comparisons. That is O(n²) time, with O(n) space for the chain lengths. It is fast enough here, but we can do better.

## Take the pair that ends first

Three of those pairs, `[1, 3]`, `[3, 5]` and `[0, 9]`, all contain 3. A chain can hold only one of them. The picture below compares the room each would leave.

<figure data-figure="room"></figure>

Only the right end matters. Whatever fits after a later end also fits after an earlier one. So take the pair that ends first.

That turns the search into one pass. Sort by right number and remember one number, `last_end`, where the last taken pair ends. If the next pair starts after `last_end`, take it and move `last_end` to its end. Otherwise skip it.

Watch the closed part grow in the picture below. Each pair is compared with its edge and with nothing else.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why it is safe

Take any longest chain and look at its first pair. Swap it for the pair that ends first of all. The new one ends no later, so the rest of the chain still follows it, and the length is the same. Now repeat the argument on the pairs that start after that end.

### Two near misses

Sorting by left number looks just as natural. The picture below runs it on `[[1, 10], [2, 3], [4, 5], [6, 7]]`, where a long pair starts first.

<figure data-figure="by-left"></figure>

The other slip is testing `left >= last_end`. On `[[2, 5], [5, 7], [8, 9]]` that takes all three pairs, but `[5, 7]` can't follow `[2, 5]`. The answer is 2.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each pair, so the sort decides the total. The sorted copy takes O(n) space.
