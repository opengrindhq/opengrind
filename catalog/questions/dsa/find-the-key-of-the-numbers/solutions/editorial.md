## Pad the numbers and compare columns

Picking the lowest of three digits is easy. The care goes into picking the right three. A three-digit number and a four-digit number don't start at the same place.

So write every number as text and put zeros in front until it has four characters. Now 729 becomes 0729. Its 7 stands for seven hundred, and it sits in the hundreds column with the other hundreds digits.

After that, each column can be settled by itself. Find its lowest digit and add it to the end of the key. At the end, read the finished text as an integer, and the zeros at its front are gone.

The picture below runs this on the fourth example. Watch the key fill in from left to right. Its digits come from all three numbers.

<figure data-figure="columns"></figure>

### Why it's correct

The key's digit in one column depends only on that column. The code looks at all three digits there and keeps the lowest. With four columns settled that way, the key is the one the question asks for.

The extra zeros must go in front. Put them behind, and every digit of a short number moves into the wrong column. The picture below shows that mistake on the same numbers.

<figure data-figure="zeros-behind"></figure>

The test `same-digits-five` catches it. Three fives should give 5, but zeros behind them give 5000.

Returning the smallest of the three numbers fails too. For 1234, 1243 and 1324, that gives 1234. The key is 1223: its tens digit comes from the third number and its last digit from the second.

### Cost

There are always three numbers and four columns, so the work never grows. That is O(1) time and O(1) space.

## Read each place with division

The first approach turns numbers into text and then text back into a number. We can read the digits without any text.

Divide 5438 by 100 and drop the remainder. That leaves 54, and the digit we want, the hundreds digit, is now last. The remainder after dividing by 10 picks it out: `54 % 10` is 4.

**A short number needs no padding, because dividing it by a bigger place leaves 0.** For 729, dividing by 1000 leaves 0. That is the digit padding would have put there.

The key is built as a number too. Multiplying it by 10 moves its digits one place to the left, and the new digit takes the empty ones place. So each pass does `key = key * 10 + smallest`.

The picture below visits the places 1000, 100, 10 and 1. In one grid, watch the last digits. In the other, watch the key grow.

<figure data-figure="division"></figure>

### Why it's correct

Each pass compares the same three digits as one column of the padded text. The places run from 1000 down to 1, so the key's digits arrive from left to right. A zero at the front adds nothing to the number, so there is nothing to remove at the end.

The direction matters. Going from the ones place up with the same step builds the key backwards. On `same-digits-five` that also returns 5000 instead of 5.

### Cost

Four passes over three numbers is a fixed amount of work: O(1) time. The code keeps only a few small numbers, so it is O(1) space. Neither approach is slow. This one saves the text and the conversions.
