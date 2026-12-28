You have some bags of magic beans. Bag `i` holds `beans[i]` beans, and every bag starts with at least one.

You may take beans out of any bags, as many as you like from each. You can't put beans back or move them to another bag.

When you finish, every bag that still holds beans must hold the same number. A bag may be emptied completely, and empty bags don't count.

<figure data-figure="question"></figure>

Return the fewest beans you have to take out. If the bags already match, return 0.

## Constraints

- `1 <= beans.length <= 10^5`
- `1 <= beans[i] <= 10^5`
- The answer can be too large for a 32-bit integer.
