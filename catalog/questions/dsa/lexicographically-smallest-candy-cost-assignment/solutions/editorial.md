## Count candy by candy, then rank

The costs look tangled together, because giving one candy a low cost takes it from another. But only one thing about a candy matters here: how many times it is bought.

So count first. Take the triples one by one, and add `X` to the count of every candy from `L` to `R`.

The picture below runs this on the fourth example, `triples = [[1, 3, 7], [2, 5, 2], [4, 6, 9]]` with 6 candies. Each blue cell is one write.

<figure data-figure="fill-each-candy"></figure>

Now hand out the costs. Cost 1 saves the most on the candy that is bought the most. So go from the most bought candy to the least, and give out 1, 2, 3 and so on. Watch what happens when two candies are bought equally often.

<figure data-figure="hand-out-costs"></figure>

The answer is `[6, 3, 4, 1, 2, 5]`.

### Why this is the smallest total

Suppose a candy bought 11 times costs 3, and one bought 9 times costs 1. Trade the two costs. The first saves 2 on each of 11 pieces, and the second pays 2 more on each of 9. The total falls by 4.

So in the cheapest choice, a candy bought more often never costs more than one bought less often. Only candies with equal counts can trade costs without changing the total.

### Why ties go to the lower number

"Lexicographically smallest" means that the first place where two answers differ decides. Among candies with equal counts, the lowest number comes first in the answer. So it takes the lowest of their costs, then the next candy takes the next one.

Breaking ties the other way fails on `m = 3`, `triples = [[1, 3, 1]]`. It returns `[3, 2, 1]`. The total is the same, but the answer should be `[1, 2, 3]`.

### Cost

The sort takes O(m log m) time for `m` candies. The counting is the slow part. With 100,000 triples that each cover 100,000 candies, it makes 10 billion writes. That is O(n × m) for `n` triples. The counts and the order take O(m) space.

## Count purchases, then rank candies

The ranking is fine. We only need the counts faster.

A triple adds the same `X` to every candy it covers. So, reading from left to right, its pieces appear once and disappear once. Everything between is a repeat.

So write only the changes. Keep a list `diff`, where each box says how a candy's count differs from the count of the candy before it. For each triple, add `X` at `L`. Take it away at `R + 1`, the first candy past the triple.

The picture below does this for the same three triples. Watch the third one: it starts where another has just ended.

<figure data-figure="two-changes"></figure>

Box 4 needs both changes: −7 and +9 make 2. That is why we add to a box and never overwrite it.

Now turn the changes back into counts. Walk along the candies with a total that starts at 0, and add one box at each candy.

<figure data-figure="add-up"></figure>

The counts are 7, 9, 9, 11, 11, 9, the same as before. From here, hand out the costs exactly as in the first approach.

A list of changes like `diff` is called a difference array. The running total over it is a prefix sum: the sum of every box up to and including this one.

### Why the total is right

Take one triple. Before `L`, it has added nothing to the total. From `L` to `R`, it has added `X`. After `R`, it has added `X` and taken it away, which makes 0. So the total at a candy counts exactly the triples that cover it.

Candy `R` is still covered, so the pieces must come off one box later. Taking them off at `R` breaks the first example: it returns `[2, 1, 3, 4]` instead of `[3, 1, 2, 4]`. A triple can also end at candy `m`, so `diff` has a spare box after it.

### Cost

Each triple makes two writes, however long it is, and the walk reads one box for each candy. The sort is now the largest part for the candies. Together that is O(n + m log m) time. The boxes, the counts and the order take O(m) space.
