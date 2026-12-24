## Carry from the right, starting at k

Adding two numbers is easy. The hard part is that one of them is a list of up to 10,000 digits.

The direct way is to join the digits into one number, add `k`, and split the sum again. But a 64-bit integer holds only about 19 digits, so it overflows. A type with no size limit gives the right answer. But building and splitting a 10,000-digit number digit by digit is slow. Each digit touches the whole number built so far, which adds up to O(n²) steps.

So add on the digits themselves, as you would on paper. Start at the right. Add up one column, write the last digit of its total, and pass the rest to the column on its left. What is passed on is called the carry.

On paper you would also split `k` into digits, one for each column. That means two lists of digits, which may differ in length. There is a shorter way.

**`k` is itself a number of ones, so all of it can be the first carry.** No digit of `k` has to be picked out. Each column writes one digit and passes the rest on, so the digits of `k` move left by themselves.

The picture below adds 481 and 99. Watch the carry: it starts at 99 and shrinks as it moves left.

<figure data-figure="columns"></figure>

The code finds the digit to write with `total % 10`, and the new carry with `total // 10`. It keeps the digits in `written`, ones first, because adding at the end of a list moves nothing. One turn at the end puts them in reading order.

### When num runs out first

`num` may end while a carry is left. That carry is part of the sum, so keep going without a digit from `num`. The picture below adds 74 and 1234.

<figure data-figure="past-the-end"></figure>

### Why it is right

Take a total of 130 in the tens column. It writes 0 there and passes 13 to the hundreds. Thirteen hundreds are the same as 130 tens, so nothing is lost. The same holds in every column.

The walk ends only when no digit and no carry is left. By then every part of the sum has been written.

### The traps

If you stop when `num` runs out, the carry still in hand is lost. The picture below adds 309 and 1000, and gives back 309. The test `top-carry-trap`, 99 plus 1, catches it too.

<figure data-figure="carry-lost"></figure>

Another slip is to start with only the last digit of `k`. The first carry must be all of `k`. On `long-k-trap`, 74 plus 1234 would give 78.

A `num` of `[0]` needs no special case. With `k = 7`, the total is 7 and the carry is 0, so the answer is `[7]`.

### The cost

The walk visits each of the n digits of `num` once. After that, each step takes one digit off the carry. The carry is never more than `k`, which has at most five digits, so only a few steps are added. The time is O(n).

Paper addition with `k` split into digits is O(n) as well. Starting the carry at `k` doesn't make it faster. It saves the splitting and the second list.

The answer takes O(n) space. Beyond it, the code keeps only a few numbers.
