## Find the last digit first

Writing a positive number in hex is like base 10 with six more digits. A negative number is the hard case, because the answer may not use a minus sign.

The simplest way is to count in hex, one at a time, from 0 up or down to the number. It is correct, but -2,147,483,648 takes over two billion steps. We want one step for each digit.

### Take out full sixteens

In base 16 the places are worth 1, 16, 256 and so on. All but the last are made of full sixteens. **So full sixteens never touch the last digit. What is left over must be that digit.** It is at most 15, so it always fits in one.

The count of full sixteens holds the other digits. Writing it is the same question with a smaller number. The picture below writes 255.

<figure data-figure="full-sixteens"></figure>

In code, what is left over is `pattern % 16`, and the full sixteens are `pattern // 16`. The string `0123456789abcdef` turns a value into its digit.

### Go below zero

The machine keeps this number in 32 bits, called its pattern. Four bits make one hex digit, so a pattern is eight digits. Count down past 0, and watch what comes after eight zeros.

<figure data-figure="count-back"></figure>

There are 4,294,967,296 patterns, which is 2 to the power 32. **Read as a plain positive number, a negative number's pattern is its value plus that many.** After that one addition, the same loop works. The next picture writes -15.

<figure data-figure="last-digit-first"></figure>

C++ and JavaScript skip the addition: they read the same bits as an unsigned number, one that is never negative. Java has no unsigned `int`, so it works on the bits: `& 15` keeps the last four, and `>>> 4` drops them and fills with zeros.

### Why it is correct

Each step splits the number into full sixteens and one digit, so nothing is lost. The number shrinks every time and reaches 0. The last number is between 1 and 15, so the answer never starts with a 0.

### The near misses

It is tempting to write the size and put a minus sign in front. The next picture tries that on -15, then checks the right pattern.

<figure data-figure="minus-sign"></figure>

Zero needs its own line. The loop never runs for it, so the text would be empty. Return `"0"` before starting.

The digits are found last one first, so turn them around. On -15 the order found is `1fffffff`, and the answer is `fffffff1`. The JavaScript version adds each digit in front instead.

### Cost

A 32-bit number has at most eight hex digits, so the loop runs at most eight times. That is O(1) time and O(1) space, against two billion steps for counting.
