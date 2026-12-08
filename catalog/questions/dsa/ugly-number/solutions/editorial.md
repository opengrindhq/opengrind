## Trial division up to the square root

Reject zero and negative numbers first. Then try each divisor from two up to the square root of `n`. Every divisor that divides evenly must be two, three or five. Any other divisor means a prime factor outside the set, so the answer is false. After the loop, what is left is either one or a prime bigger than the square root. That prime is allowed only if it is two, three or five.

This is correct and reads at most about 46,000 divisors for any input in range, so it is fast enough for a single number. But the same check can be done with far less work.

## Divide out two, three and five

Reject zero and negative numbers. Then, for each of 2, 3 and 5 in turn, divide `n` by that factor as long as it divides evenly. Each allowed factor comes out completely, however many times it appears. If anything other than 1 is left, it has a prime factor outside the set.

Take 30 as a walkthrough. Dividing by 2 gives 15. Dividing by 3 gives 5. Dividing by 5 gives 1. The result is one, so 30 is ugly.

Each division shrinks the number, and the loops only ever step through three factors, so the time is O(log n) and the space is O(1).
