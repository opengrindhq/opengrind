## Count up through the free numbers

Start at 1 and walk upward. Skip any number that is already in the list, and add each free number to the total until k of them have been taken. This is correct, and simple: a set holds the list, and the loop runs once per candidate. But when k is a hundred million, the walk visits about that many numbers, and in Python that is far too slow. The time is O(k + n), with O(n) space for the set.

## Take whole gaps

Sort the list and drop repeats, so each value appears once. Walk through the values in order and keep the last value passed, starting from 0. The free numbers between the last value and the next one form a gap of length `next - last - 1`. Take as many as still needed from that gap, and add their sum in one step. The sum of the consecutive numbers from `a` to `b` is `(a + b) × count / 2`, so a whole gap costs one formula.

When the values run out and some numbers are still needed, they come right after the largest value, and one more formula covers them.

Take the first example, `[3, 1, 3, 8]` with k = 2. The distinct sorted values are 1, 3 and 8. Before 1 there is no gap. Between 1 and 3 is the free number 2, so it is taken, with 1 still needed. Between 3 and 8 are the free numbers 4 to 7, and the first of them, 4, is taken. The total is 2 + 4 = 6.

Sorting dominates, so the method is O(n log n) time, O(n) space.
