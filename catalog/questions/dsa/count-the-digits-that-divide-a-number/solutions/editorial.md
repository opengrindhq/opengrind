## Count with remainders

Testing one digit is easy: `num % d == 0` is given in the question. The hard part is small and easy to miss. `num` has two jobs here, and they get in each other's way.

The simplest way keeps them apart. Turn `num` into text, read each character as a digit, and test it against `num`. That is one division for each digit, and the numbers here have at most nine digits. It is a good answer already. It only stores the digits a second time, as text.

Arithmetic can read the digits without the text. The last digit is `num % 10`, and dividing by 10 takes it off. Repeat until `num` is 0. This saves only the small piece of memory the text used. The number of tests stays the same.

But now `num` shrinks as we read it, and every test needs the original number. So keep a copy, `original`, before the first digit comes off. `num` brings up the digits, and `original` is what we test them against.

The picture below runs this on 1256. Compare the first column, which loses a digit in every row, with the third, which never changes.

<figure data-figure="same-number"></figure>

### Why it's correct

Each pass takes exactly one digit off `num`, and the loop stops only when none is left. So every position gets one row: none is skipped, and none is tested twice. Each row asks the question's own test, with the number the question named. The count goes up exactly when that test passes.

There is no digit 0 in `num`, so we never divide by zero. A number with one digit always gives 1, because it divides itself.

### The mistakes to avoid

**Testing against the number that is left.** Without the copy, it is easy to take the digit off and then test it against what `num` has become. The picture below does that on 1256. The digit 2 is tested against 1, so it is missed.

<figure data-figure="after-the-cut"></figure>

The same code gives 1 for 36, but the answer is 2. There, the 6 is tested against 3 and missed. The code still gives the right answer for some numbers, such as 1111, so one passing test proves little.

**Counting each different digit once.** Putting the digits in a set loses the repeats. The question counts positions, so 1111 gives 4, not 1.

<figure data-figure="every-position"></figure>

### Cost

Let `n` be the value of `num`. Each pass divides `num` by 10, so there is one pass for each digit: O(log n) time. With at most nine digits, that is at most nine passes. We keep only a few numbers, so it is O(1) space.
