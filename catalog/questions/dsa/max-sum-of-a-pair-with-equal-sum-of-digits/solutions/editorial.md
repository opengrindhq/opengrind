## Compare every pair

We want two large numbers, but size alone doesn't decide. The two largest numbers may have different digit sums, and then they can't pair.

The simplest way is to try every pair. Work out both digit sums. If they are equal, add the two numbers and keep the best total. Start the best at -1, so that is what we return when no pair counts.

The picture below runs this on the last example, `nums = [12, 40, 30, 3, 21]`. The grid has a cell for every pair: the row is the earlier number, the column the later one. A pair whose digit sums differ is crossed out, and a pair that counts turns green.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow. Six cells were green here, and only one of them was the answer.

## Sort, then pair each number with the largest of its sum

Take one number, say 12. It can pair only with numbers whose digit sum is also 3. Among those, the largest one always gives the best total. So each number needs only one partner, not all of them.

Sorting makes that partner easy to find. Go from the largest number to the smallest. The first number met with some digit sum is the largest one with that sum. Remember it, and pair every later number of the same sum with it.

Watch the columns in the picture below. Each step settles one column with at most one addition.

<figure data-figure="largest-first"></figure>

Every pair has a later number in this order. When that number's turn comes, the best partner before it is already remembered. So the best pair can't be missed.

Sorting takes O(n log n) time, and the walk after it takes O(n). The sorted copy takes O(n) space.

## Keep the two largest numbers for each digit sum

Sorting puts all the numbers in order, but we need very little of that order. Split the numbers into groups, one for each digit sum. Inside a group every pair counts, so its best total comes from its two largest numbers.

So we can walk the list once, in its given order, and keep two numbers for each group:

1. Work out the number's digit sum, and add the number to that group.
2. If the group now has three numbers, drop the smallest.
3. If the group has two numbers, compare their total with the best so far.

In the picture below, watch what happens when 3 arrives, and then 21. Each makes a third number in its group. Each time, one number is dropped, and all its pairs go with it.

<figure data-figure="keep-two"></figure>

The groups are found by their digit sum, in a table that looks up a value by its key. This is called a hash map.

### Why dropping is safe

A number is dropped only when its group holds two others at least as large. Take any pair that uses the dropped number, now or later. At least one of those two is not in the pair. Put it in the dropped number's place, and the total is no smaller. So a best pair always remains.

Keeping one number is not enough unless it is the largest so far. On `nums = [5, 50, 14, 41]`, all four digit sums are 5. Pairing each number with the first one seen gives 5 + 50 = 55. The answer is 50 + 41 = 91.

### Cost

A number has at most 10 digits, and a group never holds more than three. So each number takes constant work, and the whole walk is O(n) time.

No number up to 10⁹ has a digit sum above 81, the sum for 999,999,999. That means at most 81 groups of two numbers, however long the list is, so this is O(1) space.
