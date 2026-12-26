## Check each number's digits

A half-turn is easy to picture for one digit. The question is about whole numbers, and one digit doesn't always settle those. Both 21 and 23 hold a 2, which turns into a 5. Yet only 21 is good.

The picture below turns three numbers. Step through it and look for the one digit that decides each time.

<figure data-figure="three-numbers"></figure>

So two questions settle any number:

- Can every digit turn? A single 3, 4 or 7 leaves a gap, and the number is out.
- Does at least one digit change? That takes a 2, 5, 6 or 9. With only 0, 1 and 8, the number turns into itself.

A number is good when both answers are yes. We only need its own digits to find out. So we can take the numbers from 1 to n one at a time, ask both questions, and count.

The picture below runs this for `n = 12`. Watch the red and green digits under the line of numbers. They show why each number is crossed out, greyed or counted.

<figure data-figure="scan"></figure>

In the code, `valid` holds the answer to the first question and `changed` the answer to the second. The Python version writes each number as text and looks its digits up in `turns`. The others take the digits from the right with `% 10` and `/ 10`, and stop at the first 3, 4 or 7. The order of the digits doesn't matter, because both questions are about the number as a whole.

### Why it's correct

Each digit is turned in its own place. So the turned number is different exactly when some digit is different. And it is a number at all only when every digit reads as one. Those are our two questions, and we ask them of every number in the range.

The picture below shows the same rule on every number up to 39. Watch which numbers each question takes away.

<figure data-figure="thirty-nine"></figure>

Two near-misses each skip part of a question:

- **Counting any number with a 2, 5, 6 or 9.** This forgets to ask if the other digits can turn. For `n = 23` it counts 23 and returns 12, but the answer is 11.
- **Looking for the change only in the last digit.** This misses 20 and 21, whose first digit changes. For `n = 21` it returns 8, but the answer is 10.

### Cost

There are n numbers, and checking one takes a step or two for each of its digits. A number up to n has about log n digits, so the time is O(n log n). With n at most 10,000, no number has more than five digits, so that is at most about 50,000 digits to read.

We keep only a count, the two answers and the digits of one number, never more than five. That is O(1) space.
