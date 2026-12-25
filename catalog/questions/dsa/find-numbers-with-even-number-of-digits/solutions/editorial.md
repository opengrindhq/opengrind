## Take off the digits one at a time

A number doesn't tell you how many digits it has. You have to work that out for each one, and then check whether the count is even.

The first idea is often to list the ranges. Two digits means 10 to 99, and four digits means 1,000 to 9,999. That is easy to write, and just as easy to leave incomplete. The picture below runs it on `nums = [100000, 100000, 5, 100000]`. Watch the third range in the grid.

<figure data-figure="forgotten-range"></figure>

The largest allowed number, 100,000, has six digits. The code skips it every time and returns 0, but the answer is 3. Adding the third range would fix it, until the limit grows again.

It is safer to count the digits themselves. Divide a number by 10 and drop the remainder, and its last digit is gone: 230 becomes 23. Each division takes off exactly one digit. So the number of divisions it takes to reach 0 is the number of digits.

The picture below does this for the first example, `nums = [11, 230, 5, 1000]`. Each number has its own row, and each step takes one digit off. Watch the column where a row reaches 0, because that column is the digit count.

<figure data-figure="removals"></figure>

The rows for 11 and 1000 end under "two off" and "four off". Both counts are even, so the answer is 2.

### Why it's correct

A positive number with more than one digit is at least 10, so dividing it by 10 leaves at least 1. The loop can't stop while digits are left. A single digit divided by 10 gives 0, so the loop stops right after the last one.

Two slips are common:

- **Stopping at the last digit.** A loop that runs only while the number is 10 or more counts one digit too few. Even and odd swap places, so on `nums = [7]` it returns 1, but the answer is 0. The first example hides this slip: two of its numbers are even and two are odd, so it still returns 2.
- **Keeping the old count.** The digit count must start again at 0 for each number. Without that, `nums = [9, 10, 99, 100]` gives 1, but the answer is 2.

### Cost

Each number takes one division per digit, and here that is at most six. So for `n` numbers the time is O(n). We keep only a few counters, so the extra space is O(1).

You can also turn each number into text and check whether its length is even. That is shorter to write and does the same amount of work. It builds a small piece of text for each number, which the division avoids.
