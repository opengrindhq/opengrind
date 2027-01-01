## Lay the cards out for every number

One flip hides a number and shows another, so the cards seem tied together. With `n` cards there are `2^n` ways to lay them, far too many to try.

But only one number has to be good. So take one number at a time and give it the best layout it can have. Call it `v`. Turn every card that has `v` so that `v` faces down. Then read what faces up. If `v` isn't showing, `v` is good.

The picture below does this on the last example. Watch the `up` row: when `v` still shows there, no layout can hide it.

<figure data-figure="try-each"></figure>

This is correct, because the other cards never matter: a card without `v` can't show it. But for every side of every card, we lay out all `n` cards again. With 1,000 cards, that is 2,000 layouts of 1,000 cards, or 2 million card reads. The time is O(n²). The `up` row takes O(n) space.

## Collect the stuck numbers first

Look at the steps where `v` still showed. Each time, a single card had `v` on its front and on its back. Nothing else can go wrong. If a card has `v` on one side only, we can always turn `v` down.

So a number is stuck exactly when one card has it on both sides. We can find all the stuck numbers in one read of the cards, before trying any number. Keep them in a hash set, a collection that can tell at once whether it holds a value.

<figure data-figure="collect"></figure>

Watch the 4 on card 1. That card could hide it, but card 2 always shows 4. One such card rules out every copy of the number.

Every number that isn't stuck can be good. So the answer is the smallest of them. The picture below reads each side of each card once and asks only whether that number is stuck.

<figure data-figure="smallest"></figure>

### Why it's correct

A stuck number faces up in every layout, so it is never good. For any other number, turn each of its cards so the number faces down. It is then down on at least one card and up on none, so it is good. No number is judged wrongly, and the smallest good one is the answer.

### Traps

A number on some other card's front is not lost, because that card can be flipped. With `fronts = [5, 6]` and `backs = [6, 5]`, both numbers are on a front, yet 5 is good: flip the first card.

The answer may also be on a front only. With `fronts = [6, 3, 11]` and `backs = [9, 12, 6]`, looking only at the backs gives 6, but the answer is 3.

If every number is stuck, return 0. That is why `best` starts at 0, read as "none yet".

### Cost

We read the cards twice, and each lookup takes constant time on average. So this is O(n) time. The stuck numbers take O(n) space, when every card has the same number twice.
