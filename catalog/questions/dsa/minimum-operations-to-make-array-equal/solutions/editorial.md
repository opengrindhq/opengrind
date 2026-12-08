## Move one unit at a time

Keep moving one unit from the largest box to the smallest until every box is equal. Each move needs a scan of all `n` boxes to find the largest and the smallest, and there are about `n² / 4` moves, so the work is about `n³`: O(n³) time, O(n) space. It gives the right answer, but it is far too slow for 10,000 boxes.

## Add up the excess above the final number

The total never changes, so every box has to end on the average of the starting row. The odd numbers 1 to 2n − 1 add up to n², so that average is `n`.

Every box above `n` must give away its excess, and each move gives away exactly one unit. Each move also lowers only one box, so the number of moves is the sum of those excesses. A single loop adds them up: O(n) time, O(1) space.

Take `n = 5`: the boxes hold 1, 3, 5, 7 and 9, and the target is 5. The 7 has 2 to give away and the 9 has 4, so the answer is 6.

## Use the closed form

The excess sum has a simple shape. For even `n` it is `n × n ÷ 4` exactly. For odd `n` it is `(n − 1) × (n + 1) ÷ 4`, which rounds down to the same thing. So the answer is `n × n ÷ 4`, rounded down: O(1) time, O(1) space.

Check with `n = 5`: 25 ÷ 4 = 6.25, rounded down to 6, as the loop gave.
