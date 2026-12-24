## List every arrangement

We know the position we want, but not which digits stand there. The simplest way is to make every arrangement in order and read off the one at index `k - 1`.

To get them in order, build each one from the left and always try the smallest unused digit first. Python's `itertools.permutations` does the same when it is given the digits in rising order.

The order matters. A common shortcut makes the arrangements by swapping digits in place. The picture below runs it with `n = 3`. Watch the last two boxes.

<figure data-figure="swap-listing"></figure>

Swapping finds all six, but not in order. For `k = 6` it returns 312, and the answer is 321.

The ordered list is correct, but `n` digits have `n!` arrangements: `n × (n - 1) × ... × 1`. For `n = 9` that is 362,880 strings of nine digits. That is O(n × n!) time and space, all to use one of them.

## Step to the next arrangement

We don't have to store the list. Start from the smallest arrangement and turn it into the next larger one, `k - 1` times.

To find the next one, change as little as possible, as far right as possible. Look from the right for the first digit with a larger one after it. Swap in the smallest digit after it that is larger, then reverse everything after that place, so the rest starts small again.

<figure data-figure="one-at-a-time"></figure>

One step costs at most O(n), so this is O(k × n) time and O(n) space. The memory is gone, but `k` can be as large as `n!`. We still visit every arrangement before the answer.

## Pick each digit by its block

Position `k` has exactly `k - 1` arrangements before it. So the task is to skip `k - 1` of them, and we can skip many at once.

Arrangements that start with the same digit sit together in the list. With four digits, three are left behind each first digit, and they can be ordered in `3! = 6` ways. So every first digit leads a block of 6.

Divide the number to skip by the size of a block. The quotient is how many whole blocks to pass, so it is also the index of the first digit. The remainder is still to be skipped inside that digit's block. There, the same rule picks the next digit, with one digit fewer.

The picture below runs this with `n = 4` and `k = 16`. Watch the first step rule out three rows with one division.

<figure data-figure="skip-blocks"></figure>

Four short steps replace a walk of 15. We wrote 15 as `2 × 6 + 1 × 2 + 1 × 1`. Writing a number as counts of factorials like this is called the factorial number system.

### Why it is correct

Every block we pass lies wholly before the answer, because the number to skip is at least its size. We never pass too many, because the remainder is smaller than one block. When one digit is left, nothing is left to skip, so exactly `k - 1` arrangements were skipped.

Dividing `k` itself is the usual mistake. With `n = 3` and `k = 6`, `6 ÷ 2` gives index 3, but the digits only have indexes 0 to 2. Take away 1 first: `5 ÷ 2` gives index 2, the digit 3.

### Cost

There are `n` steps. Each does one division, then removes a digit from a list, which can move up to `n` others. So it is O(n²) time, which for nine digits is almost nothing. The unused digits and the answer take O(n) space.
