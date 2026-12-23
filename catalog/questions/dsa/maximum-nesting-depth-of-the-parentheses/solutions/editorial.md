## Running count

The string holds many pairs, but only the ones open at the same moment count. In `(1)+(2)+(3)` there are three pairs, and never more than one is open.

Take any point in the string. The pairs open there are the opening parentheses before it, minus the closing ones before it. The slow way is to count both again from the start at every point. That is O(n²) time, and it repeats almost all of its work.

Moving on by one character changes that number by at most one. So we can carry it along instead of counting again:

- `(` opens a pair around what comes next, so add one.
- `)` closes the pair opened last, so take one away.
- A digit or an operator changes nothing.

This running count is the depth. The answer is the highest value it reaches, so keep the best one seen.

The picture below reads `((1)((2)))`. Each column is the depth after one character. Watch the first `)`: depth falls by one, not to zero, because the outer pair is still open.

<figure data-figure="count"></figure>

### Why it's correct

The count starts at 0, when nothing is open. Each character then changes it exactly as it changes the number of open pairs, so the two always match. The depth rises only at a `(`, so checking the best there is enough. With no parentheses the count never moves, and the answer is 0.

### Two ways to get it wrong

**Counting every opening parenthesis.** That adds up pairs that were never open together. On `(1)+(2)+(3)` it returns 3, but the answer is 1.

**Setting the count to zero at a closing parenthesis.** This works on side-by-side pairs, so it can look right. But a `)` steps out of one pair, not all of them. The picture below runs this slip on the same string. The first `(` turns red when the count forgets it.

<figure data-figure="reset"></figure>

It returns 2, but the answer is 3.

### Cost

Each character is read once and takes constant work, so this is O(n) time. We store two numbers, the depth and the best, so it is O(1) space. No stack is needed: with one kind of parenthesis, a stack would hold identical items, and only its size would matter.
