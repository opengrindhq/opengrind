## One pass, keeping the digits of the number before

Two numbers can share a digit that sits in a different position in each, so lining them up is not enough.

### The plain way

The sum is easy: add each number as you pass it. The work is in the pairs.

Take each pair of neighbours. Compare every digit of one with every digit of the other, and stop when two are equal. If none are, the pair fails.

A number here has at most 10 digits, so a pair costs up to 100 comparisons. For 100,000 numbers that is about 10 million, which still runs in time. But it reads the same digits again and again.

### A shortcut that fails

It is tempting to compare only digits in the same position: first with first, second with second. The picture below tries that on `[12, 31]`, the test `same-position-trap`. Watch where the 1 sits in each number.

<figure data-figure="same-position"></figure>

### Give each digit its own column

**A pair passes when some digit is in both numbers, so only which digits a number has matters, not where they sit.** There are just ten digits. Give each one a column, and fill the columns of the digits a number has. A digit that repeats fills its column once.

Now two numbers share a digit exactly when some column is filled for both. In code, the filled columns are a set: a collection that holds each value once and can quickly say whether a value is in it.

Each number is a neighbour of the one just before it. So one pass is enough, keeping only that number's digits, called `previous`. The picture below walks `[120, 205, 5]`. Watch the lower row move up at each step.

<figure data-figure="walk"></figure>

The next picture walks `[10, 22, 303, 9]`. Watch what happens to `total` after the first pair fails.

<figure data-figure="broken-pair"></figure>

### Why it's correct

Equal digits always fill the same column, and different digits never do. So a shared digit can't be missed, and none can be made up. Every pair is checked once, when its second number is read. `verified` starts at 1 and drops to 0 only when a pair fails. A list with no number or one number has no pair, so it stays 1.

### The traps

- **Stopping at the first failed pair.** The total still needs the rest. `[10, 22, 303, 9]` would give 32, not 344.
- **Setting `verified` again for each pair.** A later pair that passes would hide an earlier failure. In `[10, 22, 2]` the first pair fails and the last passes, so the answer is `[0, 34]`. The test `random-ids` catches it.
- **Checking every pair in the list.** In `[12, 23, 34]`, 12 and 34 share nothing, but they are not neighbours. The answer is `[1, 69]`.
- **Losing the number 0.** A loop that takes off the last digit until 0 is left finds no digits in 0. Then `[0, 0, 0]` fails, though its neighbours share the digit 0.
- **A total that is too small to hold the sum.** It can reach 10¹⁴, so C++ and Java need a 64-bit integer.

### Cost

Let d be the most digits a number has, at most 10. Each digit is put in a set once and looked up once, so the time is O(n × d). Next to the plain way, a pair takes about 20 small steps instead of up to 100. Both are fast enough here, so the gain is modest. The space is O(d), for the digits of two numbers.
