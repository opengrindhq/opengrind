## Add the most plentiful allowed letter

Build the string one letter at a time. The hard part is choosing which letter to spend, because a letter used now can't split a run later.

One idea sounds right. Always add the letter with the most copies left, and end the string when that letter would make three in a row. The picture below runs it on two a's, one b and five c's.

<figure data-figure="stop-early"></figure>

It ends with `cc`, while an a or a b would still fit. A blocked letter is only blocked for now. Any other letter splits the run, and then the blocked one may go in again.

So keep the choice and change what happens when it is blocked: **add a letter from the biggest pile that is allowed**. Only the last two letters matter. If they are the same, that letter waits for one step. Otherwise no letter waits.

Why the biggest pile? Its copies are the hardest to use up, because they need other letters between them. Spending it first saves the other letters for when they are needed as splitters.

The picture below runs the same example. Watch the greyed pile: it has to wait, but the string goes on.

<figure data-figure="biggest-allowed"></figure>

All eight letters are used. Choosing the best option at each step, and never undoing it, is called a greedy algorithm. Here the choice compares three counts. With many different letters, a max-heap would hold the piles and hand over the biggest one quickly.

### Why no string is longer

If every pile ends empty, the string uses every letter, so nothing can beat it. The other ending is that one letter still has copies, but it is blocked and the other piles are empty. The picture below reaches that ending with one a and six c's.

<figure data-figure="left-over"></figure>

Two c's are left over, and that can't be avoided. A single a leaves two gaps, one on each side, and a gap holds at most two c's. So `ccacc` is as long as a string can be.

This holds for any counts. Suppose c is left over at the end. Then c must have been the biggest pile whenever it was allowed. Had another pile caught up with it, that pile would have supplied enough splitters to use up every c. So each of the other letters went in only when c was blocked, right after a pair of c's. Every gap between them is full, and no string can hold more.

### Two easy mistakes

- Ending the string at the first blocked letter returns `cc` on `a = 2, b = 1, c = 5`. The answer has eight letters.
- Checking only the last letter forbids pairs. With two a's and nothing else, that returns `a`, but the answer is `aa`.

### Cost

Each pass of the loop adds one letter, and compares only three piles. So the time is O(a + b + c). The string itself takes O(a + b + c) space, and beyond it we keep only three counts.
