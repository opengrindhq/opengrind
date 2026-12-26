## Add place by place, carrying to the left

It is tempting to turn both arrays into integers, add them, and turn the sum back. But an array can have 1,000 digits, and a 64-bit integer holds only 64. With integers of any size it works, but each of the n steps then touches a number up to n digits long. That is O(n²) work.

Adding on paper never needs the whole number. Line up the last digits and start on the right. Add one place, write one digit, and carry what doesn't fit to the left.

What is hard here is the carry. In base two, a total of 2 becomes a 1 in the next place. In base -2, a 1 in the next place to the left counts as -2 in this place, not 2. So to move a 2 left, we carry **-1**, because -1 × -2 = 2.

That means a total can also be -1, when a carry of -1 meets two zeros. Now write 1, which is 2 too much. A carry of 1 counts as -2 in this place, so it takes the extra 2 away.

The picture below adds 111 and 111, which is 3 + 3. Watch the third place, and then the two places after the arrays end.

<figure data-figure="places"></figure>

The digits come out from right to left, so the code turns them around at the end.

### Why it is right

Each place writes a digit and makes a carry. Together they must be worth exactly the total. The picture below checks that for each total.

<figure data-figure="totals"></figure>

So nothing is lost at any place, and no place meets a total outside the table. In code, the digit is `total % 2`. The carry is `-((total - digit) / 2)`.

### The traps

**The sign of the carry.** Carrying 1, as base two does, gives the wrong number as soon as a place totals 2. The picture below shows it on the test `double-carry`, 11 plus 11.

<figure data-figure="wrong-sign"></figure>

**The remainder of -1.** In C++, Java and JavaScript, `-1 % 2` is -1, which is not a digit. Write `((total % 2) + 2) % 2` instead. The third example, 111 plus 111 in the first stepped picture, catches this.

**The last carry.** The loop runs while either array has a digit or the carry is not zero. Stop when the arrays end, and the third example returns `[1,0]`.

**Leading zeros.** Two numbers can cancel. On the test `cancels-to-zero`, 11 plus 1 is -1 + 1, and the loop writes 0 twice. Drop the leading zeros, but keep one digit so that zero is still `[0]`.

### The cost

Say the arrays have n and m digits. The loop handles one place per pass. After both arrays end, a carry adds at most two more passes: -1 writes 1 and carries 1, and that 1 is the last digit. Turning the digits around and dropping leading zeros take one more walk each. So the time is O(max(n, m)).

The answer has at most max(n, m) + 2 digits, so the space is O(max(n, m)).
