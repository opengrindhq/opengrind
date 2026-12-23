## Test every person

Anyone at the party could be the celebrity, and you can't tell who from one look at the matrix.

The simplest way is to test each person `c`. Row `c` says whom they know, so it must be all 0. Column `c` says who knows them, so it must be all 1. The cell where the two cross is skipped, because knowing yourself doesn't count.

The picture below runs this on the fourth example, one person per step. The cells read are tinted, and the cell that fails a person is red.

<figure data-figure="test-each"></figure>

It is correct, because it checks the definition for every person. But look at persons 0 and 1. Testing each of them read the same two cells. We learned something about both people the first time, and used it for only one.

In the worst case the test compares nearly every pair of people. For 100 people that is about 10,000 look-ups. The cost is O(n²) time and O(1) space.

## Keep one candidate, then check it

Read one cell: does person `a` know person `b`?

- **Yes.** Then `a` is not the celebrity, because a celebrity knows nobody else.
- **No.** Then `b` is not the celebrity, because everyone else knows a celebrity.

So every question about two people rules one of them out, whatever the answer.

Start with person 0 as the candidate and go through the others in order. If the candidate knows the next person, that person takes over. If not, the candidate stays. Watch one person get crossed out in every step.

<figure data-figure="one-out"></figure>

Four questions ruled out four of the five people. This way of dropping one possibility per question is called elimination.

### Check the one who is left

The pass proves that everyone else is out. It doesn't prove that the last person is a celebrity, because there may be none. So read their whole row and column.

<figure data-figure="check"></figure>

The second example shows why this check is needed. The pass leaves person 2, but person 2 knows person 1.

<figure data-figure="check-fails"></figure>

### Why it's correct

A person is dropped only when one cell proves they can't be the celebrity. So if there is a celebrity, they are never dropped, and they must be the one left. The check then tests the full definition. If the last person fails, there is nobody else to try, so the answer is `-1`.

The direction of the switch matters. Take `graph = [[1, 0, 1], [1, 1, 1], [0, 0, 1]]`. Person 0 doesn't know person 1, so person 1 is out. If you switch to person 1 there, the check fails and you return `-1`. The answer is 2.

### Cost

The pass reads `n - 1` cells. The check reads at most two cells for each other person. That is at most `3(n - 1)` look-ups, or 297 for 100 people. So it takes O(n) time. It stores only the candidate, which is O(1) space.
