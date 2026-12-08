## Halve until it stops dividing evenly

Reject zero and negative numbers first. For a positive number, keep dividing by two while it is even. A power of two halves all the way down to one. Any other factor leaves something behind that is not one.

Take 12. Halving gives 12, 6, 3, and then 3 is odd. The result is 3, not 1, so 12 is not a power of two. The loop runs at most about 31 times for any input in range: O(log n) time, O(1) space. That is fast enough, but there is a shorter route.

## One set bit

In base two, a power of two has exactly one digit equal to 1. Eight is 1000 and sixteen is 10000. Subtracting one flips that lone 1 to 0 and turns every digit to its right into 1, so 8 - 1 is 0111. AND-ing the two numbers gives 0000.

Take 12, which is 1100 in base two. Subtracting one gives 1011. Their AND is 1000, not zero, so 12 is not a power of two. Any second 1 digit survives the AND, so the test is: the number is positive and `n & (n - 1)` is zero.

That is a fixed handful of operations, so O(1) time and O(1) space.
