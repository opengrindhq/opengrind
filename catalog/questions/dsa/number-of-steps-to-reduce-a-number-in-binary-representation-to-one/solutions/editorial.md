## Simulate on the number

The rules are simple. The size of the number is what's hard: it can have 500 binary digits, and a 64-bit integer holds only 64.

The direct way is to follow the rules. Turn the string into a number, halve it when it is even, add 1 when it is odd, and count until it is 1. In binary the last digit tells you which: 0 is even, 1 is odd.

Python integers grow as needed. Java has `BigInteger` and JavaScript has `BigInt`. In C++ we keep the digits in a string and change them by hand.

The picture below follows 10110, which is 22. Each digit stays in its own column. Watch the right-hand side: a halving only drops the last digit.

<figure data-figure="every-number"></figure>

Say the string has n digits. Each step works on the whole number, which is O(n) work. There are at most about 2n steps, because each digit is dropped once and at most one addition comes before each drop. So the time is O(n²), and the number takes O(n) space. That is quick enough for 500 digits, but most of the work is copying digits that didn't change.

## Scan the digits from the right

Look at the columns in that picture again. Each digit is used once, when it is the last one, and then it is gone. The only thing it can pass to its left is a 1 from an addition. That is the carry, the same one you know from adding on paper.

So the steps for one place depend on just two things: its digit and the carry from its right. We never have to build the numbers. Go from the last digit to the second, and add the digit and the carry:

- **0** is even. Halve: one step, and the carry stays 0.
- **1** is odd. Add 1, then halve: two steps. The addition makes this place 2, so it leaves a carry of 1.
- **2** is a 0 in this place and a carry of 1 to the left. The place is already even, so one halving is enough.

The picture below counts the same 10110. Watch the carry: once it is 1, it stays 1.

<figure data-figure="digit-by-digit"></figure>

Both pictures end on 7. The first one wrote out every number to get there. This one looked at each digit once.

### The leading digit

The loop stops before the leading digit, because the goal is 1 and that digit is a 1. With no carry, the number is already 1 and nothing is left to do. With a carry it is 2, which needs one more halving. Both cases fit in one line: `return steps + carry`.

### Why the count is right

A halving removes the last digit and leaves the others alone. An addition always comes just before a halving, since an odd number plus 1 is even. So the steps split cleanly into one group for each place, and the carry is all that one group passes to the next.

### Two easy slips

Forgetting the last carry fails on `11`. The scan counts two steps, for 3 to 4 and 4 to 2, but 2 still has to become 1. The answer is 3.

Treating a total of 2 as odd fails on `10111`. It charges two steps for a place that needs only one halving, and returns 9 when the answer is 7.

### Cost

The loop reads each digit once and does constant work, so the time is O(n). It keeps only the step count and the carry, so the extra space is O(1).
