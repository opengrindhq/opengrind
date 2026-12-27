## Pay largest notes first, change the stock only when paid

The rule already says which notes to use. The hard part is timing: we learn whether the amount can be paid only after looking at the last value. By then, a careless machine has already changed.

### Taking notes out too early

The direct way is to follow the rule and take each note out as soon as it fits. If money is still owed at the end, return `[-1]`.

The picture below runs that idea on the fourth example. Watch the machine after the first withdrawal is refused.

<figure data-figure="lost-notes"></figure>

The refusal itself is right. But the customer got nothing, and the machine lost four notes. The next request, which the full machine could pay, is refused too.

### Plan first, then pay

A refusal must change nothing, and we can't know about it until the end. So we work out the whole payout on the side, and touch the machine only once the amount is paid in full.

For each value, from 500 down to 20, two numbers matter:

- `held` is how many notes of this value the machine has.
- `fit` is how many of them the amount still owed has room for. That is `due // value`, a division that drops the remainder.

The rule uses the smaller of the two. Write that count in the plan, `taken`, and lower `due`, the amount still owed.

The picture below runs both withdrawals. Watch the blue notes: they are planned, but nothing is crossed out until `due` reaches 0.

<figure data-figure="plan-then-pay"></figure>

### Why it's correct

The rule fixes each count, so there is only one plan to work out. We build exactly that plan. If it leaves money owed, the rule itself can't pay, and refusing is right.

The machine's counts change in one place, after the check. So a refused withdrawal leaves every note where it was. The test `rejected-keeps-the-500` checks this: a refused 600 must leave the 500 note for the next request.

Don't look for another way to pay. In the picture, three 200 notes would make 600, but the rule may not pass over the 500. Taking the largest choice at each step and never going back is called a greedy algorithm. Here the question demands it, even when it fails.

### Cost

A withdrawal looks at five values and does one division for each. A deposit adds five counts. Both are O(1) time, however large the amount is. Handing out notes one by one would be far slower: a billion dollars in 20s is 50 million notes.

The machine keeps five counts, and a plan is five more, so it is O(1) space.
