## Check every triple of positions

Three values can fail to be different in three ways: the first equals the second, the second equals the third, or the first equals the third. The last one is easy to forget.

The simplest way is to try every triple. Choose positions `i < j < k`, compare all three pairs of values, and count the triple when none are equal.

The picture below walks the first example, `nums = [5, 5, 3, 8, 3]`. Each column of the grid is one triple, holding its three values. Watch which columns turn green.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. An array of n values has `n × (n - 1) × (n - 2) / 6` triples, so this is O(n³) time and O(1) space. With 100 values that is 161,700 triples, which is quick. With 100,000 values it would be over 100 trillion.

## Count each value, then combine the counts

Look at the green columns again. All four hold a 5, a 3 and an 8. There are two 5s, two 3s and one 8 to choose from, and 2 × 2 × 1 = 4.

So where a value sits doesn't matter, only how many positions hold it. Any three positions have exactly one increasing order, so each choice of three is one triple.

First, count how many positions hold each value. The picture below does it for the fourth example, `nums = [6, 2, 6, 9, 2, 4]`.

<figure data-figure="gather"></figure>

Finding a count by its value like this uses a hash map, a table that finds an entry by its key. Here the key is the value from the array.

Now we need one position from each of three different groups, added up over every choice of three groups. Take the groups one at a time and keep three totals:

- `one`: the single positions so far.
- `two`: the pairs so far, from two different groups.
- `three`: the triples so far, from three different groups.

A new group of size `c` can join anything built from earlier groups. Each earlier pair becomes `c` new triples, and each earlier single becomes `c` new pairs. The picture below runs this on the four groups. Watch the two tinted cells in the row above: they are what the new group joins.

<figure data-figure="combine"></figure>

### Why nothing is missed

Every good triple uses three different groups, and one of them is taken last. The triple is added at that moment, from the pair its other two positions made earlier. So each one is counted exactly once, whatever order the groups come in.

The order inside a step matters. Update `three` first, then `two`, then `one`. In the reverse order, with `one` first, the group joins itself. On `nums = [1, 1, 1]` that mistake returns 27, but the answer is 0.

Skipping the first-and-last comparison is the slip in the slower approach. On `nums = [1, 2, 1]` it returns 1, but the answer is 0.

### Cost

One pass counts the values, with constant time on average for each. A second pass does constant work for each different value. That is O(n) time. The hash map holds one count for each of the d different values, so it is O(d) space.
