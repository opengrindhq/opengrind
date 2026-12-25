## Fill a table for every pile up to n

The three moves are easy. The hard part is that no move is always the best one.

A tempting rule is to take the biggest bite allowed every day. The picture below tries it on 20 oranges. Watch the second day, when it halves 10.

<figure data-figure="biggest-bite"></figure>

It takes 6 days. At 10, eating one orange looks like a wasted day. But it reaches 9, and 9 goes to 3 and then 1. That way takes 5 days.

So we can't pick a move without knowing what comes after it. Work out the smaller piles first. Every move leaves a smaller pile, so its answer is ready when we need it. The answer for a pile is today, plus the fewest days among the piles today's move can leave.

The picture below fills one box per pile, from 0 to 7. Each arrow comes from a pile that one move can leave.

<figure data-figure="every-pile"></figure>

This is correct, because every allowed move is tried from every pile. Filling answers from the smallest up like this is called tabulation.

It takes O(n) time and O(n) space. For 2 billion oranges that is 2 billion boxes, which is far too slow and too large. We need to find the piles that don't matter.

## Recursion on halves and thirds, remembering each pile

The table spends most of its boxes on piles reached by eating one orange, again and again. When is a one-orange day really needed?

The picture below starts from 10. Both rows end at the same pile, and one is a day shorter.

<figure data-figure="bite-sooner"></figure>

Two oranges eaten before halving do the work of one eaten after it. In the same way, three eaten before a two-thirds bite do the work of one eaten after. So before a bite, eat only the extra oranges: `pile % 2` before halving, `pile % 3` before thirds.

That leaves two plans for each pile of 2 or more. Eat the extra, then halve. Or eat the extra, then keep a third. The cost is the extra days, plus one for the bite, plus the fewest days for what is left. Keep the cheaper plan.

The picture below runs this on 20. In the tree, the purple pile is being worked out and the blue one is what its bite leaves. Watch for the orange piles, which came up before. Their answers are read from the boxes.

<figure data-figure="few-piles"></figure>

Remembering each answer like this is called memoization. It is safe because the fewest days for a pile doesn't depend on how we got there.

### Why nothing is missed

Any plan that eats more than the extra before a bite can bite sooner and finish earlier. Never biting is no better either, for a pile of 2 or more. So the best plan is always one of the two we try.

An empty pile needs its own answer, 0 days. Without it, a pile of 2 leads to a pile of 0, which leads to itself, and the calls never stop.

### Cost

Each pile we reach is `n` divided by 2s and 3s, rounded down. About log n halvings and log n thirds are possible, so there are O(log² n) different piles. Up to 2 billion, that is a few hundred.

Each is worked out once with constant work. So this takes O(log² n) time and O(log² n) space for the answers. The recursion goes only O(log n) calls deep.
