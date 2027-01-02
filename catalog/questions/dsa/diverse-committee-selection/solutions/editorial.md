## Check every trio

Listing committees by hand goes wrong in two ways. We skip one, or we count the same three people twice.

Numbering the people fixes both. Say the men come first, then the women. Three nested loops pick `first`, then a higher `second`, then a higher `third`. The numbers always rise, so each trio comes up exactly once.

For each trio, count the men. The rest are women. Keep the trio if it has at least one of each.

The picture below tries all ten trios of the first example. Watch for the one that is crossed out.

<figure data-figure="every-trio"></figure>

This is correct, because no trio is skipped or repeated. But the number of trios grows with the cube of the number of people. For 200,000 people it is over a thousand trillion. That is O((men + women)³) time and O(1) space, which is far too slow.

## Subtract the single-gender committees

The task asks only how many, so we don't need to see the trios. We need a way to count them without a list.

Start with no rule at all. How many trios can `n` people make? Pick three people one at a time. There are `n` choices, then `n - 1`, then `n - 2`. But this meets the same trio more than once, as the picture below shows.

<figure data-figure="six-orders"></figure>

So `n` people make `n × (n - 1) × (n - 2) ÷ 6` trios. This count is called "n choose 3".

Now bring the rule back. A trio breaks it in only two ways: it is all men, or it is all women. Both are easy to count. An all-men trio is any trio from the men alone, so the same formula works with `n = men`. The women work the same way.

So count every trio and take away those two kinds. Counting everything and removing what you don't want is called complementary counting. The picture below does it for 3 men and 3 women.

<figure data-figure="take-away"></figure>

### Why it is correct

Every trio is all men, all women or mixed. No trio is two of these at once. So nothing is taken away twice, and only the mixed trios are left.

Small groups need no special case. With fewer than three people, one of the factors `n`, `n - 1` or `n - 2` is 0, so the formula gives 0.

Both kinds must go. With 0 men and 5 women, taking away only the all-men trios returns 10. The answer is 0.

### Counting the mixed trios directly

A mixed trio has one man and two women, or two men and one woman. You can count each kind and add them. That gives the same answer in the same time, with a second formula for pairs.

It is tempting to pick one man, one woman, then anyone left. That counts every mixed trio twice. In a trio with two men, either man could be the one picked first. For 2 men and 1 woman it gives 2, but only one committee exists.

### Cost

There are three uses of one short formula, whatever the input. That is O(1) time and O(1) space.

The numbers get large. With 100,000 men and 100,000 women the answer is 999,990,000,000,000, far past a 32-bit integer. The product before dividing by 6 is larger still, so use 64-bit integers for the whole sum.
