## Flip the sign as you go

Adding digits is easy. The hard part is the sign: a digit doesn't show it, because it depends on the digit's place, counted from the left.

### Count the place of every digit

The simplest way follows that thought. For each digit, count how many digits stand before it. An even count means plus, and an odd count means minus. Then add all the digits with their signs.

This is correct. But if you count the digits before each digit again from the start, the work adds up. For ten digits, that is 0 + 1 + 2 and so on up to 9, or 45 digits counted. The count grows with the square of the number of digits, so this is O(d²) time for `d` digits.

### Let one sign give the next

**Two digits side by side always have opposite signs.** So there is nothing to count. Remember the sign you just used, and flip it for the next digit.

Keep a running total and a sign of 1, which means plus. For each digit, multiply it by the sign to get its term, and add the term to the total. Then flip the sign: 1 becomes -1, and -1 becomes 1.

The picture below does this for the first example. Watch the arrow carry the opposite sign to the next digit.

<figure data-figure="one-pass"></figure>

That number has an even count of digits, so it ends on a minus. With an odd count, the last digit gets a plus. The next picture shows this for `121`.

<figure data-figure="odd-count"></figure>

Taking away everything after the first digit is a common slip. It gives -2 for `121`, but the answer is 0.

A 0 adds nothing to the total, so you may want to skip it. The third example shows that it still takes a turn.

<figure data-figure="zeros-count-too"></figure>

In `3050`, the 5 comes after a 0. With the 0 counted, the 5 gets a plus, and the answer is 3 + 5 = 8. If the 0 were skipped, the 5 would get a minus, and the total would be 3 - 5 = -2.

### Why it's correct

The first digit gets a plus, as the rule says. Each flip gives the next digit the opposite sign, which is the rule again. So every digit is added once, with the right sign.

A number with one digit needs no special case. The loop runs once, and the answer is the digit itself.

### Start on the left

The last digit is the easy one to take off a number, so it is tempting to start there. The picture below does that on `4682`. Compare each sign with the correct sign below it.

<figure data-figure="signs-from-the-right"></figure>

With an odd count of digits, this version happens to be right, because the first and last digits both get a plus. With an even count, every sign is wrong.

### Cost

There is one step for each digit, so this is O(d) time. The largest input, 1,000,000,000, has only ten digits. You won't notice the gain over counting places here, but the code is shorter and has less to get wrong.

Writing the number as text takes O(d) space. The total, the sign and the term take O(1).
