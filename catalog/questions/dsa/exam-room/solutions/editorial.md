## Scan every gap on each seat

Keep the seats taken in order. For a seat call, look at each gap between two neighbouring students. A gap from seat `a` to seat `b` has its best seat in the middle, at `a + (b - a) // 2`, and that seat is `(b - a) // 2` away from the nearer student. Check the left end (seat 0, if it is free) and the right end (seat `n - 1`, if it is free) the same way. Keep the best seat, with the lowest number on a tie.

This is correct. But every seat call reads every gap, so each call costs O(k), where k is the number of students. Over up to 10^4 calls with thousands of students seated, that adds up to tens of millions of gap checks.

## Heap of gaps with lazy deletion

Each open gap is a candidate, and its best seat and distance depend only on its two ends. So the room only needs its gaps in a priority queue, ordered by distance and then by seat.

A seat call pops the top gap. Some gaps in the queue are stale: a seat inside them was taken, or they were merged, so the pop skips them. The first live gap is the answer. Taking the seat splits that gap into two smaller gaps, and both are pushed.

A leave call finds the two taken seats next to the leaving student, with a sorted set of taken seats. It removes the two gaps on either side, and pushes the one gap that joins them.

Each call does a constant number of heap and set operations, so the total cost is O(log k) amortised per call.

Walk through the first example, a row of 6 seats with `seat()` called three times. The room starts empty, so the first student takes seat 0. Now the only gap is from seat 0 to the right end, and its best seat is seat 5, 5 away. The second student takes seat 5. The gap between seats 0 and 5 has its best seat at `0 + 5 // 2 = 2`, which is 2 away. The gap also has seat 3, which is 2 away too, but the lower seat 2 wins. The third student takes seat 2.
