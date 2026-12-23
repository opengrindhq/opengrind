## Compare every pair

The distance of one pair is easy to find. The trouble is how many pairs there are.

For one pair, use exclusive-or, written `^`. It compares two numbers digit by digit in binary, and gives a 1 in each place where they differ. So the Hamming distance is the number of 1s in `nums[i] ^ nums[j]`.

Do that for every pair and add up the distances. The picture below runs it on the fourth example, `nums = [6, 5, 7, 13]`. The table has a row for each pair and a column for each place. An orange cell means that pair differs in that place. Watch the table fill one row at a time.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 10,000 numbers make about 50 million pairs. That is O(n²) time, with up to 30 binary digits to count in each pair. The space is O(1). We need the total without visiting the pairs.

## Count the ones in each column

The answer is just the number of orange cells in that table. We counted them row by row, but we can also count them column by column. A column is easier to count, because it involves only one digit of each number.

Take a single place, such as the 2s place. Two numbers differ there only when one has a 1 and the other has a 0. The picture below splits the numbers into those two groups.

<figure data-figure="one-place"></figure>

Any number from one group makes a differing pair with any number from the other. So the number of pairs that differ in this place is `ones × zeros`. We never have to look at a pair to know it.

Do this for each place and add the results. The picture below does so on the same list, starting from the lowest place. The table is there to check against: each product matches the number of orange cells in its column.

<figure data-figure="place-by-place"></figure>

In code, `(x >> bit) & 1` moves the digit we want to the end of `x` and reads it. Counting the 1s gives `ones`, and `zeros` is `n - ones`.

### Why it is correct

Each orange cell stands for one pair that differs in one place. It sits in one row and one column. So adding by columns counts it exactly once, just as adding by rows did.

When every number has the same digit in a place, one group is empty. The product is 0, which is right: no pair differs there.

### Two mistakes

Looking at too few places loses the high digits. A value of 10^9 needs 30 binary digits, so the loop must cover 30 places. On `[1048581, 0]`, a loop over only 20 places returns 2, but the answer is 3. The test `bit-twenty-set` catches it.

Comparing every number with the first one only is not enough either. On `[1, 2, 4]` it returns 4, but the answer is 6, because 2 and 4 are never compared. The test `first-compare-trap` catches it.

### Cost

There are 30 places, and each takes one pass over the list. That is 30 × n steps. The 30 doesn't grow with the list, so this is O(n) time. Only a few counters are kept, so it is O(1) space.
