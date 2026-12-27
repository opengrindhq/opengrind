## Try every hat for every person

A hat given to one person is gone for everyone after them. So we can't count each person's choices on their own and multiply.

The simplest way is to try everything. Person 0 takes a hat from their list, then person 1 takes one that is still free, and so on. When everyone has a hat, that is one way. Then step back and try the next hat.

The picture below runs this on the first example. Watch the two orange boxes.

<figure data-figure="every-assignment"></figure>

It is correct, because every choice is tried and a taken hat is never given again. But the choices multiply. Ten people who like all 40 hats have about 3 quadrillion ways, and this search visits each one. That is O(40ⁿ) time, with O(n) space for the hats taken.

## Sweep the hats, track who is served

In both orange boxes, hats 1 and 2 are gone, and person 2 picks from the same free hats. So we could solve that once and remember it. But then we would remember which hats are taken, and there are over a billion sets of up to ten of the 40 hats.

There are far fewer people than hats, so turn the question round. Take the hats one at a time, and let each hat pick a person or stay unused.

Now look at the same two ways from the hats' side.

<figure data-figure="same-group"></figure>

Both hats are behind us, so it no longer matters who wears which. What comes next depends only on who already has a hat. **So for each group of people served, one number is enough: how many ways lead to it.** Ten people make only 1,024 groups.

When a hat comes up, take each group in turn. Anyone outside the group who likes the hat can take it. That makes a group with one more person, and the smaller group's number is added to it. If the hat stays unused, every number stays as it is.

In the picture below, watch the numbers for P0 and P1 together, then for everyone.

<figure data-figure="sweep"></figure>

### Storing a group as a number

Give each person one bit, which is 1 once that person has a hat. A whole group then fits in one integer, called a bitmask. Persons 0 and 2 make binary `101`, which is 5. Giving person `p` a hat turns on bit `p`.

This is dynamic programming over subsets, or bitmask DP. The answer is the number for the mask with every bit on.

### Why the largest mask goes first

One hat can serve only one person. So when a hat comes up, the number we start from must not include that hat yet.

Giving out a hat turns a bit on, so it always lands on a larger mask, further right in the picture. If we go through the masks from largest to smallest, a number is changed only after we have finished starting from it. The picture below goes the other way, on the test `shared-pair`.

<figure data-figure="smallest-first"></figure>

It returns 6, and the answer is 2.

### Why nothing is missed or counted twice

In any valid way, each hat goes to one person or to nobody. Read hat by hat, that is exactly one path through the groups. Two different ways differ at some hat, so they are two different paths.

### Cost

There are 40 hats, `2ⁿ` groups and at most `n` people to try for each: O(40 · 2ⁿ · n) time. For ten people that is about 400,000 steps. One number for each group takes O(2ⁿ) space.
