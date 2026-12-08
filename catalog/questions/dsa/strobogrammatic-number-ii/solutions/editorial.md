## Try every number of that length

Go through every number from 0 up to 10 to the power n, pad each one to n digits, and skip any that start with 0 when n is more than 1. A number is kept when turning it around gives the same digits: the digit at each place, turned, must match the digit at the mirror place. This is correct, but for n = 14 there are ten quadrillion numbers to check. It only works for very short lengths.

## Build pairs from the outside in

A strobogrammatic number is a stack of pairs. The first and last digits form a pair, the second and second-last form the next pair, and so on, working inward. Each pair has few choices:

- The outermost pair can be 1 and 1, 6 and 9, 8 and 8, or 9 and 6. The 0 and 0 pair is out, since the number would start with 0.
- Any inner pair can also be 0 and 0.
- If the length is odd, the middle digit is 0, 1 or 8, since those are the only digits that turn into themselves.

Build the list one pair at a time. Start with the empty number, and for each pair, extend every number built so far with each of that pair's choices. Keep a left part (the digits from the front) and a right part (the turned digits from the back). At the end, join the left part, the middle digit if any, and the right part read backwards.

For n = 3, there are 4 outer pairs and 3 middle digits, so 12 numbers. One of them is `619`: the outer pair is 6 and 9, and the middle digit 1 turns into itself.

Every branch of this build is a valid number, so the work is proportional to the answer, which is about 5 to the power n divided by 2 numbers of length n.
