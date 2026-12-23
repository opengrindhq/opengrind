## Spend a ten before three fives

A $20 customer is owed $15, and there can be two ways to pay it. Pick the wrong one, and someone further down the line can't be paid.

One way out is to try both ways at every $20 and see whether any path serves the whole line. That is correct, but each such choice can double the paths. With many $20s in the line, that is far too many. We want a rule that picks the right way at once.

First, see what the till has to hold. A $5 needs no change. A $10 needs one $5 back. A $20 needs a $10 and a $5, or three $5s. No one is ever owed as much as $20, so a $20 is useless as change. Two counts are enough: the $5s and the $10s.

### A rule that fails

Suppose we pay every $20 with three $5s when we have them. The picture below runs that rule on the line `[5, 5, 5, 5, 10, 20, 10]`. Watch what is left in the till for the last customer.

<figure data-figure="fives-run-out"></figure>

The till holds a $10, but the customer needs a $5. The $20 had taken the bills everybody else depends on.

### What each way leaves behind

Go back to the moment that $20 arrived. The picture below pays the same till out both ways, then asks what the leftover bills are good for.

<figure data-figure="two-ways"></figure>

Two $5s can stand in for a $10 every time, but a $10 can't stand in for two $5s. So hand over the $10 whenever you can, and save the $5s. The picture below runs the same line with this rule.

<figure data-figure="ten-first"></figure>

Taking the choice that looks best now, and never going back on it, is called a greedy algorithm. Here it is safe, and we can say why.

### Why it's never worse

Compare two tills after a $20: one kept two extra $5s, the other kept a $10. The second till can use its $10 only for a later $20, together with a $5. At that moment the first till hands over its two extra $5s and the same $5. Everything else it pays the same way. So whoever the second till can serve, the first can too.

When the till has no $10, three $5s are the only way left. The picture below shows that case on the second example, and then a $20 that can't be paid at all.

<figure data-figure="no-ten"></figure>

The opposite mistake is to forget that a $10 can be given back. On `[5, 5, 10, 20]` the till holds one $5 and one $10 when the $20 arrives. A rule that only gives $5s returns `false`, but the answer is `true`.

### Cost

Each customer takes a fixed amount of work: look at the bill, change two counts. That is O(n) time for `n` customers. Only the two counts are stored, so it is O(1) space.
