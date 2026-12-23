## Scan from every start

A balanced piece can start anywhere and end anywhere, and one bracket in the wrong place cuts it off. So first, how do we tell that a piece is balanced?

Walk along it with a count. Add 1 for an opening bracket and take 1 away for a closing one. The piece is balanced when the count ends at 0 and never drops below 0 on the way. A count below 0 means a closing bracket came with nothing left to close.

So try every start. Walk right, and note the piece each time the count is 0. Stop when the count goes below 0: every longer piece from this start holds that same closing bracket.

The picture below runs this on the fourth example, `())(()()`. The grid has a cell for every piece, and each step walks one row.

<figure data-figure="every-start"></figure>

It is correct, because a piece is skipped only when it can't be balanced. But a start may walk to the end of the string. For 15,000 opening brackets and then 15,000 closing ones, that is over 300 million steps. This is O(n²) time and O(1) space.

## Track unmatched positions on a stack

Can one walk be enough? It is tempting to count opening and closing brackets once from the left, and record a length when the two counts are equal. The picture below tries it on `((())`.

<figure data-figure="counts-only"></figure>

One opening bracket never closes, and it hides the balanced piece behind it. So a count is not enough. We need to know **where** the brackets with no partner are.

That is the key to the question. No balanced piece can hold a bracket whose partner is missing. So the longest piece ending here starts just after the last bracket that still has no partner.

Keep those positions, newest last:

1. An opening bracket has no partner yet, so add its position.
2. A closing bracket pairs with the newest opening bracket, so take that position off. The piece ending here has length `i` minus the position now on top.
3. A closing bracket with nothing to close has no partner either. Its position becomes the new bottom.

We add and take only at the top, so this is a stack. It starts with -1, the place just before the string, so that a piece starting at 0 can be measured too.

The picture below runs it on the fourth example. Watch the last two pairs: the second one closes, and its piece reaches back over the first.

<figure data-figure="no-partner"></figure>

### Why it is correct

Look at the step where a pair closes. Every bracket after the top position has a partner inside that stretch, so the stretch is balanced. The bracket at the top has none, so no balanced piece ending here can reach back to it. The length measured is the longest one that ends at this bracket. Every balanced piece ends at some closing bracket, so the best one is measured.

The traps are the two kinds of bracket with no partner. In `())()(`, a closing bracket sits between the two pairs. Counting pairs and doubling gives 4, but the answer is 2. In `((())`, an opening bracket is left over, and the two counts miss the answer, 4.

### Cost

Each position goes on the stack at most once and comes off at most once, so this is O(n) time. If every bracket opens, the stack holds them all: O(n) space.
