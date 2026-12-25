## Test every number

The rule is easy to check on a finished number. The hard part is that very few numbers pass it.

Start with the plain way. Go through every number with `n` digits, compare each digit with the one before it, and keep the number if every gap is `k`.

The picture below does this for two digits and a gap of 4. Each step runs to the next number that fits. Watch how much turns grey in between.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But there are 9 × 10^(n-1) numbers with `n` digits. For `n = 9` that is 900 million, and the answer never holds more than 1,556. The time is O(10^n × n), since checking one number takes up to `n` steps. The space is O(n + answers), for one number's digits and the list we return.

## Grow the numbers one digit at a time

Most of those numbers break the rule at their first two digits, and we still tested them all. So don't write a number down and then check it. Build it so that it can't break the rule.

Say the last digit so far is `last`. Only two digits can come next: `last + k` and `last - k`. Each one counts only if it is from 0 to 9.

The picture below fills the same grid this way. Watch each row: we work out which columns fit, and never look at the others.

<figure data-figure="next-digit"></figure>

Longer numbers work the same way, because the digits before the last one don't matter. Start with 1 to 9. In each round, add one more digit to every number we have. After `n - 1` rounds the numbers have `n` digits, and they are the answer.

The picture below runs this for three digits. Some numbers split in two, and the others have only one way to go on.

<figure data-figure="rounds"></figure>

Each round finishes a whole level before the next one starts, so this is a breadth-first search. You can also follow one number to its full length, then go back and change its last choice. That is backtracking, and it finds the same numbers.

### Why nothing is missed or repeated

Take any number in the answer. Its first digit is one of our nine starts. Each later digit is `k` away from the one before, so it is one of the two we try. That gives exactly one path to the number, as long as the two candidates are different digits.

When `k` is 0 they are the same digit. Adding both would double the copies in every round, and `trap-repeat-zeros` would return 1111 eight times. A set of the two candidates keeps just one.

The other traps are in the range check. A 0 is banned only as the first digit, so 40 belongs in the answer on `min-size-n2-k4`.

### Cost

Could we build many numbers that die before reaching `n` digits? The picture below joins digits that are 6 apart, so building a number is walking along the lines. Look for the digits with no line.

<figure data-figure="dead-ends"></figure>

Only a first digit can die out. Any later digit was reached by a step of `k`, so a step back is always allowed. After the first round, every number we hold leads to at least one answer of its own.

So from then on, no round holds more numbers than the answer does. With `n - 1` rounds and constant work for each number, the time is O(n × answers). The space is O(answers), for the current round and the next one.
