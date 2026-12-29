## Recount both players for every split

One more level for Alice is one level fewer for Bob. So both scores change with every split, and Alice needs the first split where hers is bigger.

The direct way tries each split in turn. Give Alice 1 level, then 2, and so on up to `n - 1`. Each time, add up her levels and add up Bob's. Return the first number where she has more.

The picture below runs this on the fourth example, `possible = [0, 1, 1, 1, 0, 1]`. The top row is the list. Each row under it is one split. A cell there shows what its level is worth: 1 if it can be cleared, -1 if not.

<figure data-figure="recount"></figure>

It is correct: it tries the smallest numbers first, so the first one that works is the fewest. But every row adds up all `n` levels again. For 100,000 levels that can be about 10 billion additions. This is O(n²) time and O(1) space.

Compare one row with the next. Only one level changed hands.

## Total once, then walk with Alice's running score

Look down the scores in that picture: -1 and 3, 0 and 2, 1 and 1, 2 and 0. Each pair adds up to 2. It has to, because 2 is what all six levels are worth together. A split only decides who gets which part.

So if you know the total and Alice's score, you know Bob's:

`bob = total - alice`

Alice's score is cheap to keep up to date. Each new split adds one level to it. So add up all the levels once, then walk from the left. At each level, add its point to `alice`, subtract to get `bob`, and compare.

The picture below runs this on the same example. Watch the blue cells: after the first pass, each row reads only one.

<figure data-figure="walk"></figure>

A score kept this way is a prefix sum: the sum of everything from the start up to here. One variable is enough, because each split needs only its own.

### Why it is right

At split `k`, `alice` holds exactly the first `k` levels. The levels left over are Bob's, so the subtraction gives his exact score. The walk tests every split from the smallest up, so the first win is the fewest levels.

Don't skip splits, though. Alice's lead can grow and then shrink, so a win at one split says nothing about the next. A binary search, which halves the range at each test, can miss the first win. On the test `mixed-twelve`, she wins with 1, 2, 3 and 9 levels but with none in between. Halving the range there lands on 9, and the answer is 1.

Alice can also win with a negative score. On `[0, 0, 0, 0, 0]`, the test `all-impossible`, she wins with 1 level: she has -1 and Bob has -4. Compare her score with Bob's, never with zero.

### When no split works

A tie is not a win, and Bob must keep the last level. The picture below shows both on the third example.

<figure data-figure="no-split"></figure>

Stopping one level early matters. On the test `late-lead`, Alice would be ahead only if she played all ten levels. That leaves Bob with none, so the answer is -1, not 10.

### Cost

One pass finds the total and one tests the splits, so this is O(n) time. It keeps only a few numbers, such as `total`, `alice` and `bob`, which is O(1) space.
