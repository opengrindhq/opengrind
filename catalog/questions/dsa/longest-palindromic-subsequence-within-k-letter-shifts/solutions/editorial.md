## Try every subsequence

Two choices are tangled together here: which letters to keep, and where to spend the operations.

Start with the second. In a palindrome, the first kept letter must equal the last, the second must equal the one before the last, and so on. So the kept letters form pairs from the outside in, and a middle letter needs no partner. Making a pair equal costs the distance between its letters. The alphabet is a circle, so there are two ways round, `gap` and `26 - gap`. Take the shorter. Call each operation a move.

That settles the cost of any choice of letters. So try every choice, add up its pairs, and keep the longest one that costs at most `k`.

The picture below runs this on `azc` with 2 moves. Watch the bracket: it gives the moves between the outer two kept letters.

<figure data-figure="every-choice"></figure>

This is correct, because the answer is one of the choices. But each extra letter doubles their number. With `n` letters there are about 2^n choices, and checking one takes `n` steps. The time is O(2^n · n), which never finishes for 200 letters. The space is O(n), for the choice being checked.

## Table over stretches and budgets

Look at the two end letters of the string. Either the palindrome uses both as its outer pair, or at least one end is skipped. Each case leaves a shorter stretch of the string:

- **Skip an end.** Nothing is paid, so the shorter stretch still has the whole budget.
- **Pair the ends.** Pay their distance. The stretch between them gets what is left of the budget, and the pair adds 2.

So the length of a stretch's best palindrome depends on two things: the stretch, and the budget it is given. Work out the answer for every stretch at every budget from 0 to `k`, shortest stretches first. Then each new answer only reads answers already written down.

The picture below fills this table for `ayzb` with 2 moves, one stretch per step. Watch the blue cells. Each one sits as many columns to the left of its green cell as the pair costs, because paying leaves a smaller budget.

<figure data-figure="budgets"></figure>

The last cell is the whole string with the whole budget, so it is the answer. Solving every stretch of a string from the shorter stretches inside it is called interval dynamic programming.

### Why nothing is missed

A palindrome in a stretch either uses both ends or leaves one out. If it uses both, they are its outer pair, and what is inside is a palindrome in the stretch between them. Both cases are tried at every budget, and the larger wins.

### The traps

Keeping a pair just because it is affordable can lose. Take `bdcba` with 1 move. Pairing the outer `b` and `a` spends the move, and only one letter fits inside, which makes 3. Skip the `a` instead. Now the two `b`s match for free, and the move turns `d` into `c`, which makes 4. So compare the pair with both ways of skipping an end.

Measuring the distance straight across puts `a` and `z` 25 moves apart. They are 1 apart. On `az` with 1 move that mistake returns 1, but the answer is 2.

### The cost

There are about n²/2 stretches, and each has `k + 1` budgets. Each cell reads at most three others. The time is O(n² · k), about 4 million cells at the limits. The table stores every one of them, so the space is O(n² · k).
