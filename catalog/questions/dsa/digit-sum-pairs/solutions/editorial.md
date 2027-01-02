## Compare every pair

Numbers with equal digit sums can sit anywhere in the list, and one number can belong to many pairs.

The simplest way is to check them all. Work out each number's digit sum first: take the last digit, add it, drop it, and repeat. Then compare each number's digit sum with that of every later number. Looking only at later numbers means no pair is counted twice.

The picture below walks the fourth example, `nums = [12, 15, 21, 30, 6]`. The grid has a cell for every pair: the row is the earlier number, the column the later one. Equal digit sums turn the cell green. Different ones cross it out.

<figure data-figure="compare-all"></figure>

It is correct, because no pair is skipped. But each comparison settles only one cell. With 100,000 numbers there are about 5 billion cells. That is O(n²) time, which is too slow. The stored digit sums take O(n) space.

## Count by digit sum

Look at 30 in the example. Its digit sum is 3, and so are those of 12 and 21 before it. So 30 is the later half of two pairs. We don't need to know which numbers those are, only how many there are.

So keep a count for each digit sum as you go. Walk the list once, and for each number:

1. Work out its digit sum.
2. Read how many earlier numbers had that digit sum. If it is new, that is 0.
3. Add that count to the total.
4. Raise the count for that digit sum by one, and move on.

The picture below runs this on the same list. Watch the grid: one look now settles a whole column. Then read the "matches before" row under the list. Its numbers, 0, 0, 1, 2 and 1, add up to the answer, 4.

<figure data-figure="count-sums"></figure>

Finding a count by its digit sum like this uses a hash map, a table that finds a value by its key. Here the key is the digit sum and the value is its count.

### Why nothing is missed

Every pair has an earlier number and a later one. When the walk reaches the later one, the earlier one is already counted. So each pair is added exactly once, in the later number's column.

The order matters: read first, then raise the count. If the count goes up first, every number pairs with itself. On `nums = [42]` that mistake returns 1, but the answer is -1.

That -1 is the other trap. A total of 0 means no pair was found, so the last line must turn it into -1. On `nums = [1, 2]`, returning the total as it is gives 0.

### Cost

Each number costs one pass over its digits, then one read and one write of a count. A value up to M has about log M digits, so this is O(n log M) time. Here that is at most 10 digits, so the time grows in step with the list.

The table holds one count for each different digit sum, not for each number. Under these limits the largest digit sum is 81, from 999,999,999. So there are at most 81 counts, however long the list is. In general that is O(log M) space.

The total can be far larger than the list. If 100,000 numbers all share one digit sum, they make about 5 billion pairs, which doesn't fit in 32 bits. Keep the total in a 64-bit integer.
