## Test each position

Positions run from 1 to the length `n`. A position is special when it divides `n` with no remainder. For each position, test that with a single division, and when it passes, add the square of the value stored there.

Take the first example, `[5, 6, 7]`. The length is 3. Position 1 divides 3, so the value 5 counts. Position 2 does not divide 3. Position 3 does, so the value 7 counts. The total is 25 + 49 = 74.

The loop runs once for each position, and each step does constant work. The time is O(n), and the space is O(1), since only one running total is kept.

The list is at most 50 long, so this is quick. A faster method exists that only tries positions up to the square root of the length, but it is not needed here, and it is easier to get wrong.

Be careful with a length that is a perfect square. A position whose partner is itself must be counted once, not twice.
