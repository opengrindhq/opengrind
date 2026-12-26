## Repeated summation by slicing

One position changes both averages at once. You can't tell which split is closest without working out both sides.

The direct way does that at every position. Cut the list after position `i`, add up each part, divide by its count and round down. Keep the position with the smallest difference so far.

The picture below runs this on the fourth example, `nums = [8, 1, 10, 6, 9]`. Its grid has a row for each position tested. Blue numbers are added into the left sum, and orange ones into the right sum.

<figure data-figure="both-sides"></figure>

It is correct, because every position is tested. But each position adds up all `n` numbers again. For 100,000 numbers that is 10 billion additions, so this is O(n²) time. The two copied parts hold `n` numbers between them, which is O(n) extra space.

Compare one row of the grid with the next. Only one number changes colour, yet both sums start again.

## Running prefix sum

Moving one position along takes one number from the right part and gives it to the left. So the left sum needs one addition: add `nums[i]`.

The right sum needs no adding up either. Every number is on the left or on the right. So the two sums always make the total of the whole list:

`right_sum = total_sum - left_sum`

One pass finds the total. A second pass carries the left sum along, subtracts to get the right sum, and compares the two averages. The left sum is called a prefix sum: the sum of everything up to a position.

The picture below runs this on the same example. Watch the grid: each row reads one number, and the grey cells are the adding up we skip.

<figure data-figure="running-left"></figure>

### Why it is right

At position `i`, `left_sum` holds exactly the numbers up to `i`, and the subtraction leaves exactly the rest. So both averages are the same ones the slow way finds. Every position is tested, so the smallest difference can't be missed.

You can't stop early. In the example the differences are 2, 4, 1, 3 and 6: they rise before they reach the smallest.

### Ties and the last position

At the last position the right part is empty, and dividing by its count would divide by 0. The rule says its average is 0. That position is still a real answer. The picture below shows it winning on the first example, `nums = [4, 2, 0]`, just after a tie.

<figure data-figure="last-position"></figure>

A loop that stops one position early never tests it. On `[10, 0]`, the test `two-elements-last-wins`, that loop returns 0, but the answer is 1.

For ties, compare with `<`. An equal difference then changes nothing, so the lowest position stays. With `<=`, a later tie would replace it.

### Rounding and size

Round each average down before you subtract. On `[1, 1, 3, 2]`, the test `trap-floor-division`, every difference is 1, so the answer is 0. Rounding to the nearest whole number makes the difference at position 2 come out as 0, and returns 2.

The total can reach 100,000 × 100,000, which is 10 billion. That doesn't fit in a 32-bit integer, so C++ and Java need a 64-bit one.

### Cost

One pass finds the total and one tests the positions, so this is O(n) time. It keeps a few numbers and no copy of the list, which is O(1) extra space.
