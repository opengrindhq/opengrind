## Sort the distinct values

The third largest value would be easy to find in a sorted list, if no value repeated. Repeats are the hard part.

Take `nums = [9, 9, 9, 4, 2]`, which is already in order, largest first. The picture below reads its third place, then drops the repeats and reads it again.

<figure data-figure="each-once"></figure>

With the repeats kept, the third place holds 9, but the answer is 2. So drop the repeats first. Putting the numbers in a set does this, because a set holds each value once. Then sort what is left, largest first.

If there are at least three distinct values, the third one is the answer. If not, return the first one, which is the largest.

This is correct and short. Sorting takes O(n log n) time, and the set takes O(n) space. But it puts every value in order, and we only read one place. We can do less work.

## Keep the three best in one pass

Once three larger distinct values have been read, a number can never be the third largest. So we need to remember only the best three.

Keep three slots, with the largest value first. Read the list once. Each number does one of three things:

- It is already in a slot. It is a repeat, so skip it.
- It beats a held value, or finds an empty slot. It takes that place, and the values below move down one. If the slots were full, the third value falls out.
- It is smaller than all three held values. Skip it.

The picture below runs this on the fourth example. Watch the orange line, which marks the value in the third slot. It only ever rises, and a value below it is out for good.

<figure data-figure="hold-three"></figure>

The line ends at 9, so the answer is 9. The value 4 fell out when 6 arrived. When 4 came back, we didn't need to remember it. It was below the line, so it was skipped like any small number.

### Why nothing is missed

A value leaves the slots only when three larger distinct values are held. From then on, the third slot never gets smaller, so that value can't be the answer. Repeats of a held value never take a second slot. So at the end the slots hold the largest distinct values of the whole list, in order.

### When a slot stays empty

A list may have fewer than three distinct values. Then the third slot is never filled, and the answer is the first slot. The picture below shows it on `nums = [4, 10, 4]`.

<figure data-figure="short-list"></figure>

### The traps

Compare each number with all three slots, not only the first. On `nums = [7, 3, 3, 1]`, checking only the first slot lets 3 in twice. The code then returns 3, but the answer is 1.

An empty slot also needs a mark that no input can equal. The smallest 32-bit integer looks safe, but it can be in the list. On `nums = [-2147483648, 0, -2147483648, 7]` it is the answer, and code that uses it to mean "empty" returns 7. Python can use `None`, and JavaScript `-Infinity`. C++ and Java can keep the slots in 64-bit integers and start them at the smallest 64-bit value.

### Cost

Each number is compared with at most three held values, so its work is constant. That makes O(n) time for the whole list. Three slots take O(1) space, however long the list is.
