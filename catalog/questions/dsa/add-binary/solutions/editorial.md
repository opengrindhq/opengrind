## Add column by column with a carry

It is tempting to turn both strings into integers, add them, and turn the sum back. But a string can have 10,000 digits, and a 64-bit integer holds only 64. In most languages that overflows. So we work on the digits themselves.

You already know how, from adding on paper. Line the numbers up on the right and start with the last column. Add its digits. Write one digit of the total under the column, and carry anything left over to the column on its left.

Base two only changes when a column is full. A digit can be 0 or 1, so a total of 2 no longer fits. Two in one column is worth one in the next column to the left. So 2 is written `10`: write 0 and carry 1. And 3 is written `11`: write 1 and carry 1.

That gives one rule for every column. The digit to write is `total % 2`, and the carry is `total // 2`.

The code keeps one position in each string, `i` and `j`, both starting at the last digit. Each pass reads the digit at `i` as `x` and the digit at `j` as `y`. A string that has run out gives 0. Then `total` is `x + y + carry`.

The picture below adds 1110 and 110. Watch the two columns on the left. In the eights column `b` has already ended. In the sixteens column both strings have, and only the carry is left.

<figure data-figure="columns"></figure>

The digits come out from the ones up, which is backwards. So the code collects them in a list and turns the list around once at the end. Putting each new digit at the front of a string may copy the whole string every time, which is slow for long inputs.

### Why it is right

Each column adds everything that belongs to its place: both digits and the carry. What it writes and what it carries are together worth exactly that total. So no part of the sum is lost.

The carry is never more than 1. The largest total is 1 + 1 + 1 = 3, which is `11` in base two. So one variable is all that passes from column to column.

### The traps

The loop must run while `a` has a digit, or `b` has a digit, or the carry is not zero. Leave out the carry, and the answer can lose its first digit. The picture below shows it on 1111 plus 1.

<figure data-figure="carry-lost"></figure>

Another slip is to stop adding when the shorter string ends, and copy the rest of the longer one as it is. The test `carry-into-leftover` catches it: 1011 plus 1. The ones column carries 1 into digits that `b` doesn't have, and that carry must still be added to them.

### The cost

Say the longer string has n digits. Each pass handles one column, and a last carry adds at most one more pass. Turning the digits around takes n steps too. So the time is O(n).

The answer has at most n + 1 digits, so the space is O(n).
