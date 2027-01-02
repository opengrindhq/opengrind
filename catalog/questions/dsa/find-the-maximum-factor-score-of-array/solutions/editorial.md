## Score every choice

Dropping a number pulls the score two ways. The GCD can go up, because fewer numbers have to share the divisor. The LCM can go down, because fewer numbers have to divide it. Looking at one number alone doesn't tell you which side wins.

So try them all. With `n` numbers there are only `n + 1` choices: drop none, or drop any one. To score a choice, walk the list, skip the dropped number, and keep a running GCD and a running LCM.

To take `x` into a running LCM `l`, compute `l / gcd(l, x) × x`. Dividing by the GCD first stops the factors they share from being counted twice. The running GCD starts at 0 and the running LCM at 1, because those values change nothing when the first number joins.

The picture below scores every choice for `[12, 5, 18, 6]`, one row at a time. Watch the GCD when the 5 goes.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. Scoring the full list first matters: on `[2, 3, 5]`, dropping nothing scores 30, and every drop scores less.

Each of the `n + 1` choices walks `n` numbers, and each GCD takes up to about log V steps, where V is the largest value it handles. That is O(n² log V) time and O(1) space. With 100 numbers it is about 10,000 steps of the walk, which is quick.

## Combine both sides of the gap

Every row of that grid walks the list again, yet neighbouring rows keep nearly the same numbers. On a long list, that repeated work is what makes it slow.

Look at one row. Dropping the number at position `i` leaves two groups: the numbers before `i` and the numbers after `i`. If we know the GCD of each group, the GCD of those two values is the GCD of everything left. The LCM works the same way.

So walk the list twice:

1. **Left to right.** At each position, store the GCD and LCM of the numbers before it. At the end of the walk we also have them for the whole list, which scores the choice of dropping none.
2. **Right to left.** Carry the GCD and LCM of the numbers after the position. Join them with the stored pair, score the gap, then take the number in and move on.

Values stored for everything before a position are called prefix values. Those for everything after it are suffix values.

In the picture below, the small grid joins the two sides. In the large one, blue cells come from the first walk and orange cells from the second.

<figure data-figure="two-sides"></figure>

### Why it is correct

An integer divides every number left exactly when it divides every number on both sides. That is the same as dividing both sides' GCDs, so the largest such integer is the GCD of the two. The same argument with multiples gives the LCM.

At either end, one side is empty. Its GCD is 0 and its LCM is 1, and joining with them changes nothing. Starting an empty side's GCD at 1 is a common slip: 1 is the GCD of 1 and anything, so a drop at that end gets GCD 1, whatever is left. On `[2, 3]` it returns 6, but dropping the 2 leaves 3, which scores 9.

The order inside the second walk matters too. Score the gap first, and only then take `nums[i]` into the right side. The other way round, the dropped number is still counted. On `[30, 1, 30]` that returns 30, and the answer is 900.

### Cost

Two walks, with a few GCDs at each position, take O(n log V) time. The stored pairs take O(n) space. The LCM of 1 to 30 is 2,329,089,562,800, so the values need 64-bit integers in C++ and Java.
