## Choose each letter from the two piles

Every letter has to be used. So an early choice can leave you with only b's at the end, and nothing to split them.

You could try every order of the letters until one works. With five a's and three b's there are only 56 orders. With 100 of each, there are far too many to try. We want to choose each letter once and never go back.

Think of the letters still to place as two piles. The bigger pile is the hard one to use up, because its letters need the other letter to split them. So use the bigger pile, every time. The picture below tries that on four a's and two b's.

<figure data-figure="bigger-only"></figure>

It looked at the piles but not at the string. Only the last two letters can block the next one. If both are already the letter you want, that pile waits for one step, and the other letter goes in.

So the rule is: **use the bigger pile, unless that makes three in a row**. The picture below runs it on the same letters. Watch the pile that turns grey.

<figure data-figure="look-back"></figure>

### Why the bigger pile?

A simpler rule takes turns, one b and one a. It compares the piles only once, to pick who starts. The picture below runs it on three a's and seven b's. Watch the bracket: it marks how far b is ahead.

<figure data-figure="one-each"></figure>

Taking turns spends one a on every b, so the lead stays. Our rule spends one a on every two b's. On the same letters, watch the bracket shrink.

<figure data-figure="two-for-one"></figure>

Choosing the best option at each step, and never undoing it, is called a greedy algorithm.

### Why it never gets stuck

The rule never writes three in a row. The only danger is that a pile has to wait and the other one is empty. The picture below shows what that would mean, with b as the pile that waits.

<figure data-figure="no-place-left"></figure>

The picture has b as the bigger pile from the start. With the letters swapped, the same holds for a.

What if the piles are level at some point? One letter goes in, and the other pile is now one bigger. Its letter is free to go in next, so the piles are level again. This repeats to the end. A pile can only have to wait when the two are level, and then the other pile still has a copy.

### Edge cases

If one count is 0, the other is at most 2, or no valid string exists. The rule then writes `a`, `aa`, `b` or `bb`. If both are 0, the loop never runs and the answer is the empty string.

### Cost

Each pass of the loop places one letter and looks at two counts and two letters. So the time is O(a + b). Trying every order is far slower. Here no letter is ever taken back. The string takes O(a + b) space, and beyond it we keep only the two counts.
