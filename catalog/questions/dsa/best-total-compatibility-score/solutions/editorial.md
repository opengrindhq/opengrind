## Try every pairing

The best mentor for one student may be the one a later student needs most.

First we score every student against every mentor, by counting the answers they share. After that, only this grid of scores matters.

The tempting plan is to let each student in turn take the best mentor still free. The picture below runs it on the fourth example. Watch what the first choice leaves for S1.

<figure data-figure="best-free"></figure>

S0 wins one point, and it costs S1 three. Picking in order never looks at what is left, so we have to compare full totals.

The safe way is to try every pairing. Give the first student any mentor, and the next student any mentor still free. When everyone has a mentor, keep the total if it is the highest so far.

The picture below does this on the third example. Each path down the tree is one pairing.

<figure data-figure="every-pairing"></figure>

No pairing is skipped, so the answer is right. But `m` students have `m!` pairings. Eight students have 40,320, which still runs in time here. Twelve would have about 479 million.

The search scans `m` mentors at each step, and the scores compare `n` answers for each of `m²` pairs. That is O(m! · m + m² · n) time and O(m²) space.

## Best total for each set of taken mentors

Look again at the orange circles. After two students, one path had taken M0 then M1 for a total of 1. Another took M1 then M0 for a total of 5.

Either way, M0 and M1 are gone and S2 is next. Whatever S2 can add to the 1, it can also add to the 5. So the 1 can never win.

**For each set of mentors taken, only the best total matters.** Who took which mentor no longer does.

We don't need to store whose turn it is. Each student takes one mentor, so the number of mentors taken is the number of the next student.

In the picture below, each set of mentors has a box. Watch the boxes with two mentors: two totals arrive at each, and one is kept.

<figure data-figure="every-set"></figure>

### Storing a set as a number

Give each mentor one bit, which is 1 once that mentor is taken. M0 counts 1, M1 counts 2 and M2 counts 4, so the set of M0 and M2 is 5. A number used this way is called a bit mask.

Taking a mentor always makes the number bigger. So we go through the sets from 0 upwards. Every way into a set comes from a smaller number, so its total is final before we go on from it.

This is dynamic programming over subsets, or bitmask DP. The answer is the total of the full set, `(1 << m) - 1`. Keep the brackets: `1 << m - 1` means `1 << (m - 1)`, the set with only the last mentor. On `example-3` that returns 3, not 9.

### Why nothing is missed

Every pairing is a path that adds one mentor at a time, starting from no mentors. We try every free mentor from every set. A total is dropped only when the same set has one at least as high, and that one can finish in all the same ways.

### Cost

There are `2^m` sets, and each tries at most `m` mentors. With the scoring, that is O(2^m · m + m² · n) time. The totals and the scores take O(2^m + m²) space. Eight students need 256 boxes, and twelve need only 4,096.
