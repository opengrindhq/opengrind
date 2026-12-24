## Prepend each digit to the answer

It is tempting to turn both strings into integers and add those. But a string here can have 10,000 digits, and a 64-bit integer holds at most 20. So we work on the digits themselves.

You already know how, from adding on paper. Line the numbers up on the right and start with the last column. Add its two digits. If the total is 10 or more it doesn't fit in one column, so write its last digit and carry 1 to the left.

That gives one rule for every column. The digit to write is `total % 10`, and the carry is `total // 10`.

The code keeps one position in each string, `i` and `j`, both starting at the last digit. Each pass reads the digit at `i` as `x` and the digit at `j` as `y`. A string that has run out gives 0. Then `total` is `x + y + carry`.

The picture below adds 9835 and 347. Watch the two columns on the left. In the thousands, `num2` has already ended. In the ten-thousands both strings have, and only the carry is left.

<figure data-figure="columns"></figure>

The digits come out from the ones up, but we read a number from its largest place. So this version puts each new digit at the front of the answer. The picture below runs the same addition and shows the answer string after every step.

<figure data-figure="copies"></figure>

Five digits took ten copies. For n digits the copies are 1 + 2 + 3 and so on, about n²/2 in all. So the time is O(n²), where n is the length of the longer string. The space is O(n) for the answer. Some languages put part of this copying off, but it is better not to depend on that.

## Carry from the right and reverse at the end

The columns were never the slow part. The copying was, and it came from writing at the front.

A list has room at its end, so adding a digit there moves nothing. Collect the digits in the order they come, then turn the list around once. The picture below does this for the same two numbers.

<figure data-figure="append"></figure>

### Why it is right

Each column adds everything that belongs to its place: both digits and the carry. What it writes and what it carries are together worth exactly that total. So no part of the sum is lost.

The carry is never more than 1. The largest total is 9 + 9 + 1 = 19, which writes 9 and carries 1. So one variable is all that passes from column to column.

### The traps

The loop must run while `num1` has a digit, or `num2` has a digit, or the carry is not zero. Leave out the carry, and the answer can lose its first digit. The picture below shows it on 999 plus 1.

<figure data-figure="carry-lost"></figure>

Another slip is to stop adding when the shorter string ends, and copy the rest of the longer one as it is. The test `carry-into-tail` catches it: 8 plus 1992. The carry has to pass through both 9s and turn the 1 into a 2.

### The cost

Each pass handles one column, and a last carry adds at most one more pass. Turning the digits around takes one more pass over them. So the time is O(n).

The answer has at most n + 1 digits, so the space is O(n).
