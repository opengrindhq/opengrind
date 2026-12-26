## Sort by bit count, then by value

This is a sort, but not by size. In the first example, 12 comes before 7. What decides is how many 1 bits a number has, and its size counts only when two numbers tie.

So start with what the rule asks for first. Count the 1 bits of each number, then sort by those counts. The picture below does only that, on `[12, 7, 3, 9, 6]`. Look at what the last step leaves undecided.

<figure data-figure="count-only"></figure>

The 7 is in the right place. The other four have two 1 bits each, so this sort sees them as equal. It has no reason to put 3 before 12.

The fix is to give the sort both rules at once. A sort can use a **key**, a value worked out from each item and compared in its place. Let the key be a pair: `(number of 1 bits, value)`. Pairs are compared by their first parts. The second parts are used only when the first parts are equal.

The picture below makes each key and then sorts. Watch which part of the key decides each time.

<figure data-figure="two-part-key"></figure>

In C++, Java and JavaScript, the code passes the sort a function that compares two numbers. It checks the same two things: the smaller count first, then the smaller number.

### Counting the 1 bits

Python writes the number in binary with `bin(x)` and counts the character `1`. C++ and Java have a built-in count. The JavaScript code looks at the last bit with `x & 1`, adds it to the count, and shifts the number right until nothing is left.

### Why it is correct

If two numbers have different counts, the first part of the key puts the one with fewer 1 bits first. If the counts match, the second part puts the smaller number first. Those are the two rules of the question. Two numbers with the same key are copies of one number, so their order doesn't matter.

Two near-misses each break one rule:

- **Sorting by the count alone.** On `[7, 6, 5]`, both 6 and 5 have two 1 bits. In Python the ties keep their order, so the list comes back as `[6, 5, 7]`. The answer is `[5, 6, 7]`.
- **Using the length of the binary form.** 8 is `1000`, four digits long with a single 1 bit. 7 is `111`, shorter but with three. On `[8, 7]` a sort by length puts 7 first, but the answer is `[8, 7]`.

### Cost

A value of at most 10,000 fits in 14 bits, so one count is a small, fixed amount of work. Sorting `n` numbers takes O(n log n) time. The new list takes O(n) space.
