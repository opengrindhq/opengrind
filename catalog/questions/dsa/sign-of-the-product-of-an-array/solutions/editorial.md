## Multiply everything, then take the sign

The answer is only `1`, `-1` or `0`, but the product behind it can be enormous. A thousand numbers of size 100 multiply to a number with 2,001 digits.

The plain way is to work that product out and look at its sign. The picture below does it for `[-3, 50, -1, 1, -2]`. Watch when the minus sign comes and goes.

<figure data-figure="grow"></figure>

This is correct as long as the product is exact. Python's integers grow as needed. The Java and JavaScript versions use a big-integer type, and the C++ version keeps the digits in blocks of nine.

A fixed-width integer is not enough. A product of a thousand 2s, held in 32 bits, wraps around to exactly 0, and the code returns `0` instead of `1`.

The product grows to O(n) digits, and each multiplication reads them all. That is O(n²) time and O(n) space, for digits nobody asked for.

## Count the negatives and watch for zeros

Look at the picture again. The number 50 made the product much bigger, but left its sign alone. The number -1 left the size alone, but changed the sign.

**A number's size never affects the sign of the product. Only its own sign does.** There are three cases:

- A positive number leaves the product on the side where it was.
- A negative number moves it to the other side.
- A zero makes it 0, and it stays 0 from then on.

The picture below walks the same numbers again, and keeps only a count of the negatives. Watch the orange numbers: each one moves the product across.

<figure data-figure="sides"></figure>

Two moves across bring the product back to where it was. So an even count of negatives ends on the positive side, and an odd count ends on the negative side. Whether a count is even or odd is called its parity.

A zero overrides all of that. The next picture runs the same code on `[-5, 0, -4]`. Watch the number that is never read.

<figure data-figure="zero"></figure>

### Why it's correct

The product starts at 1, which is positive. If there is no zero, it changes sign exactly once for each negative number, so the parity of the count gives the final sign. If there is a zero, the whole product is 0, and the code returns `0` when it reaches it.

### Near-misses

- **Forgetting the zero.** On `[4, 0, -2]` there is one negative, so the count alone says `-1`. The product is 0.
- **Returning `-1` at the first negative.** On `[-100, -100]` the second negative undoes the first, and the answer is `1`.

### Cost

Each number is read at most once and takes one or two comparisons, so the time is O(n). Only the count is stored, and it never passes `n`. That is O(1) space, and nothing can overflow.
