## Try every number of that length

Checking one number is easy: turn it upside down and compare. The hard part is that we need all of them, and there are far too many numbers to check.

Start with the check anyway. A half turn sends the first digit to the last place, the second to the second to last, and so on. It also turns each digit. So a number passes when every digit turns into the digit standing in the opposite place.

Now go through every number with `n` digits, skip those that start with `0`, and keep the ones that pass. The picture below does this for `n = 2`. Watch how many cells each row gives you.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But there are 10ⁿ numbers, and checking one takes up to `n` steps. That is O(n × 10ⁿ) time. For `n = 14` it means 100 trillion numbers, to find only 62,500. Beyond the answer itself, it stores one number at a time.

## Build pairs from the outside in

Look at the rows of that grid again. No row gave more than one number. Once the first digit is `6`, the last digit has to be `9`. The first digit decides the last one, so there is no need to try the others.

The same holds for every two places that swap in the turn. So choose digits a pair at a time. Only five pairs survive the turn: `1 1`, `6 9`, `8 8`, `9 6` and `0 0`.

Start with the outer pair, then fill the next pair inside it, until no two places are left. At each pair, extend every number built so far with every pair that fits. The picture below builds all the numbers with 4 digits. Watch the cells: each green one is an answer.

<figure data-figure="pairs"></figure>

The code keeps each number as two parts. `left` holds the digits from the front, and `right` holds the digits from the back, last place first. So `right` is read backwards when the two are joined.

### The middle digit

When `n` is odd, one place is in no pair. The turn leaves it where it is, so its digit must turn into itself. Only `0`, `1` and `8` do. The picture below adds the middle digit for `n = 3`.

<figure data-figure="middle"></figure>

### Why it's correct

Every pair we place gives the same two digits in the same places after the turn, and the middle digit stays itself. So every number built reads the same after the turn.

None is missing either. A number that reads the same must use one of the five pairs at each swap, and we tried them all. Two different sets of choices differ in some digit, so nothing appears twice.

### Three traps

**A zero in front.** `0 0` is a good pair, but not as the outer one. For `n = 4`, allowing it adds numbers such as `0110`. Inside, it must be allowed, or `1001` goes missing.

**A `6` or `9` in the middle.** Each turns into a digit, but not into itself. `11911` reads `11611` after the turn.

**The number `0`.** For `n = 1` there is no pair, only a middle digit. `0` is a valid answer there, so a rule that drops every number starting with `0` drops too much.

### Cost

The outer pair has 4 choices, and each inner pair has 5. A middle digit has 3. For `n = 14` that is 4 × 5⁶ = 62,500 numbers.

So there are about 5^(n/2) numbers with `n` digits each. Writing them out takes O(n × 5^(n/2)) time and the same space. No method can do better, because the answer itself is that long.
