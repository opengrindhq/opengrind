## Find the last digit first

In base 7 the places are worth 1, 7, 49, 343 and so on, and each digit runs from 0 to 6. From the front, you must first work out how many places the number needs.

The simplest way avoids that question. Start at 0 and add 1 in base 7, over and over, until you reach the number. That is correct, but 10,000,000 takes ten million steps. We want one step for each digit.

### Pack in sevens

Think of the number as dots, and put 7 dots in each row. **Full rows only add sevens, so the dots left over must be the last digit.** There are never more than 6 of them, so they always fit in one digit.

The rows hold the rest of the number. How many digits do they need? That is the same question with a smaller count, so pack the rows in sevens too. Seven rows make a block of 49.

The picture below writes 50. Watch the orange cells: the full packs at one step are what the next step packs.

<figure data-figure="packs-of-seven"></figure>

In code, what is left over is the remainder, `n % 7`. The number of full packs is `n // 7`, and it becomes the new `n`.

### Why it is correct

Each step puts every row or block either in a full pack or in the digit it writes. Nothing is dropped, and nothing is counted twice. The count shrinks every time, so it reaches 0. The last count is between 1 and 6, so the first digit is never 0.

### The order and the sign

The last digit comes out first. On the first example, 49, the digits come out as 0, 0, 1. Turn them around to get `100`. The JavaScript version adds each digit in front, so it has nothing to turn.

A negative number has the same digits as its size, with a minus sign in front. The next picture writes -15.

<figure data-figure="sign-aside"></figure>

Without that last step, -1 comes back as `1`.

Zero needs its own line. There is nothing to pack, so the loop never runs and the text would be empty. Return `"0"` before starting.

### Stopping too early

It is tempting to stop once the count is 7 or less and write it as one digit. The next picture tries that on 49.

<figure data-figure="seven-is-a-pack"></figure>

A count of 7 is one full pack with nothing left over, so it needs two more steps. The number 50 breaks the same way: it comes back as `71`, not `101`. The safe rule is to go on until the count is 0.

### Cost

Each step divides the count by 7, so the number of steps is the number of digits. That is O(log n) time for a number of size n, and O(log n) space for the digits. The largest input needs only nine steps, not ten million.
