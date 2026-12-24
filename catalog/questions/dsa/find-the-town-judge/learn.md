## Pattern

Count in one pass, then read the counts. In a graph, these are each node's in-degree and out-degree.

## Key insight

Each pair changes just two counts: one more trust given by `a`, and one more received by `b`. The judge is the resident with `0` given and `n - 1` received.

## Questions that lead there

1. Show `question`. Which resident is the judge, and how did you tell from the arrows?
2. How would you test one resident using only the list of pairs? Show `test-each`, then step through it.
3. How many times does that read the same pairs? What about 1,000 residents and 10,000 pairs?
4. What must be true of the arrows leaving the judge? And of the arrows arriving?
5. If you read just one pair, whose numbers change, and by how much?
6. So what do you know about everybody after reading each pair once? Show `count-pairs`, then step through it.
7. Now how do you spot the judge? Show `find-fit`, then step through it.
8. Can a resident who trusts nobody still fail? Show `nobody-fits`, then step through it.
9. Could two residents both fit? What would each have to think of the other?

## Traps

- **Checking only who is trusted.** Ask: "Can the resident everybody trusts still trust someone?" Let them run `trap-most-trusted`.
- **Stopping at the first resident who trusts nobody.** Ask: "Who else has to trust them?" Let them run `trap-first-idle`.
- **Answering -1 whenever there are no pairs.** Ask what the two rules say in a town of one. Let them run `lone-resident`.
- **Expecting trust from all n residents, themselves included.** Ask who is left out of "everybody else". Let them run `two-trusting`.

## Prerequisites

- Lists indexed by label, with place 0 unused.
- Counting in a single pass.
