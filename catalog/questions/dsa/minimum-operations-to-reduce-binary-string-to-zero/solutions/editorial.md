## Follow the rule

The rule leaves nothing to choose, so counting the steps is easy. The size of the number is what's hard: it can have 500 binary digits, and a 64-bit integer holds only 64.

The direct way is to do what the rule says. Turn the string into a number. Subtract 1 when it is odd, halve it when it is even, and count until it is 0. In binary, the last digit tells you which: 1 is odd, 0 is even.

Python integers grow as needed. Java has `BigInteger` and JavaScript has `BigInt`. In C++ we keep the digits in a string and change the last one by hand.

The picture below follows 010110, which is 22. Each digit stays in its own column. Watch the last digit of each row, because nothing else ever changes.

<figure data-figure="every-number"></figure>

Say the string has n digits. A digit takes part in at most two steps, so there are fewer than 2n steps. Each one works on the whole number, which is O(n) work. That makes O(n²) time, and O(n) space for the number.

This is quick enough for 500 digits. But most of the work is copying digits that didn't change.

## Count the ones and the length

Look down the columns of that picture. Subtracting 1 from an odd number turns its last 1 into a 0. Halving an even number drops its last 0. So each digit is dealt with on its own, and it leaves the digits to its left alone.

That means we can price each digit without building any numbers:

- **A 1** costs a subtraction, then the halving that drops it.
- **A 0** costs only the halving.
- **The first 1** costs only the subtraction. By then it is the whole number, so subtracting 1 gives 0 and we stop.
- **Zeros before the first 1** cost nothing. They were never part of the number.

So the answer is the number of 1s plus the number of digits after the first 1. Counting the 1s in a binary number is often called popcount, or counting set bits.

The picture below prices the same 010110 in one pass. Green cells are steps that happen.

<figure data-figure="cost-by-digit"></figure>

There are 3 subtractions and 4 halvings, which makes 7, the same as before. The real steps happen from the right, and this loop reads from the left. The order doesn't matter, because no digit's cost depends on another's.

### Why nothing is missed

Every step is a subtraction or a halving. Each subtraction clears one 1, and no step ever makes a new 1. Each halving drops one digit, and only the first 1 is left at the end. So counting 1s and digits counts every step once.

### Two easy slips

**Using the length of the string.** Leading zeros are not halved away. On `00101`, counting from the full length gives 6, but 5 takes only 4 steps.

**Forgetting the all-zero string.** With no 1 in `s`, there is no first 1 to count from. The number is already 0, so return 0 before the loop.

### Cost

The loop reads each digit once, so the time is O(n). It keeps two counts and a position, so the extra space is O(1).
