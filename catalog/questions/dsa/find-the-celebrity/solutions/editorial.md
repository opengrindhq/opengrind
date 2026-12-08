## Test every person

Each person c is tested in turn. For c to be the celebrity, every other person must know c, and c must know nobody else. That is one column and one row, each checked in O(n). Doing it for all n people costs O(n^2) time and O(1) space.

With n at most 100, this is quick, so it is a valid answer. The elimination below is the better habit, because it is linear and it would still be fast if the limit were much larger.

## Keep one candidate, then check it

Start with person 0 as the candidate. Look at each other person i in turn. If the candidate knows i, the candidate cannot be the celebrity, so the candidate becomes i. If the candidate does not know i, then i cannot be the celebrity, so the candidate stays.

Each step removes one person, so after the pass one candidate is left. That candidate may still fail, so check it: everyone else must know it, and it must know nobody else. Return it if it passes, or -1.

The cost is O(n) time, with a few look-ups per person, and O(1) space.

## Walk through example 1

The matrix is `[[1,1,0],[0,1,0],[1,1,1]]`. The candidate starts as person 0. Person 0 knows person 1, so the candidate becomes 1. Person 1 does not know person 2, so the candidate stays 1. The check passes: persons 0 and 2 both know person 1, and person 1 knows nobody else. The answer is 1.
