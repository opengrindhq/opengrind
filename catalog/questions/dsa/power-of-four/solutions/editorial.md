## Divide by four until it stops dividing evenly

Being divisible by 4 is not enough. 12 is, and so is 32, but neither is a power of four. We need a test that such numbers can't slip past.

Every power of four above 1 is 4 times a smaller power of four. So when 4 divides `n` evenly, `n` is a power of four exactly when its quarter is too. That lets us swap `n` for `n / 4` without changing the answer, and keep going while 4 divides it.

The dividing stops at a number that 4 doesn't divide evenly. The only power of four like that is 1. So the answer is yes when 1 is left, and no for anything else.

The picture below runs this on the first example, 64. Watch the square shrink to a single box.

<figure data-figure="quarter-to-one"></figure>

The next picture runs the same code on the second example, 32. It stops at 2.

<figure data-figure="quarter-stuck"></figure>

Zero needs care. Four divides it evenly, and a quarter of zero is zero, so the loop would never end. Return `false` for zero and negative numbers before the loop. The test `zero-input` catches a missing check.

The number shrinks to a quarter on every pass, so this is O(log n) time. The longest run is 15 divisions, for `4^15`. It keeps only `n`, so it takes O(1) space.

## One set bit in an even position

The loop is quick already. But binary shows the answer without any loop.

Doubling a binary number moves every digit one place left and puts a 0 at the end. Doubling starts from 1, so a power of two has a single 1, and every other positive number has more. Multiplying by 4 is doubling twice, so the 1 moves two places.

Every power of four is therefore a power of two. What sets it apart is where its 1 sits. The picture below lines them up.

<figure data-figure="in-binary"></figure>

So a power of four is a positive number that passes two checks:

1. It has only one 1.
2. That 1 is at an even position, counting from 0 on the right.

**Is there only one 1?** Subtract 1 from `n`. The lowest 1 becomes 0, the 0s after it become 1s, and the digits before it stay the same. Now AND `n` with `n - 1`, which keeps a 1 only where both numbers have one. That leaves `n` without its lowest 1. If the result is 0, there was no other.

**Is its position even?** AND `n` with a number that has a 1 at every even position. The result is not 0 only when the 1 of `n` lands on one of them. A number used this way, to pick out some digits, is called a mask. In hexadecimal, each `5` is `0101`, so `0x55555555` covers positions 0 to 30.

The next picture runs both checks on 64. The rows are named as in the code.

<figure data-figure="even-one"></figure>

32 passes the first check and fails the second.

<figure data-figure="odd-one"></figure>

### Why both checks are needed

The second check only asks whether some 1 is at an even position. 12 is `1100`, and it has one there, so the second check alone would accept it. The test `twelve` catches this. In the picture below, the first check stops it.

<figure data-figure="second-one"></figure>

A 1 in binary is called a set bit, and testing bits like this is called bit manipulation.

If you write the checks in one line, keep the parentheses: `(n & (n - 1)) == 0`. In C++, Java and JavaScript, `==` is applied before `&`.

### Cost

One subtraction, two ANDs and a few comparisons, the same for any input: O(1) time and O(1) space.
