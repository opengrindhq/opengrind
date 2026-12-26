## Read each number as text

The element total is a plain sum. The digit total needs one more thing: a number has to be split into its digits.

The simplest way is to write the number as text. Then its digits already stand side by side. Read them one by one, turn each back into a number and add it. Then return the difference between the two totals.

The picture below does this for the first example, one number at a time.

<figure data-figure="as-text"></figure>

Every digit has to be added, repeats included. It is easy to lose some by collecting the different digits of a number first. The next picture runs that idea on `[11, 22]`.

<figure data-figure="repeats-dropped"></figure>

Each number loses a digit, so the digit total is 3 where it should be 6. The difference comes out as 30, and the answer is 27.

### Cost

Each digit is read once. A number up to 2,000 has at most four digits, so this is at most 8,000 small steps for the longest list. In general it is O(n log M) time for `n` numbers up to `M`, because a number up to `M` has about log M digits. The text of one number takes O(log M) space.

## Cut off the last digit

**Dividing by 10 splits a number into its last digit and everything before it.** The remainder is the last digit. The quotient, rounded down, is what is left.

So we don't need the text. Divide, add the remainder to the digit total, and go on with what is left. Stop when nothing is left. Watch how 18 and 23 take two divisions each.

<figure data-figure="last-digit-first"></figure>

The digits come out from right to left. That is fine here, because the order doesn't change a sum.

Cut a copy of the number, not the number itself. If you cut the number first and then add it to the element total, you add 0.

### Why it's correct

Each division takes one digit away and leaves the others as they were. So every digit is added exactly once before nothing is left.

A 0 needs no special case, but it must not end the loop. Take 104: the remainder is 4, and 10 is left. The next remainder is 0, but 1 is still left. The loop ends when what is left is 0, not when a digit is 0.

A number with one digit goes through the loop too. If you leave it out of the digit total, `[5]` gives 5, and the answer is 0.

### Which total is larger

The next picture shows the same run with the two totals side by side.

<figure data-figure="two-totals"></figure>

A digit in the tens place counts ten times as much in the number as it does alone. In the hundreds place it counts a hundred times as much. So a number is never smaller than its digits added together, and the two are equal only when it has one digit.

That means the element total is never the smaller one. The absolute value the question asks for never changes the result.

### Cost

There is still one step for each digit, so the time is the same O(n log M). What we save is the text: the space is O(1), a few numbers however long the list is. With at most four digits you won't notice the gain.
