## Follow the steps as written

Start the value at 1 and walk the integers from n down to 1. Keep a count of the steps taken so far. The count tells you the operation: step 0 multiplies, step 1 divides, step 2 adds, and step 3 subtracts. After step 3 the count goes back to 0, so the order starts again with multiply.

Divide rounds down. Six divided by five is 1, not 1.2, and the next steps use the whole number.

Each step is one line of arithmetic, and there are n steps in all. That makes the approach O(n) time and O(1) space.

On the sample with n = 6, the steps are these. Start at 1. The integer 6 multiplies: 1 times 6 is 6. The integer 5 divides: 6 divided by 5 rounds down to 1. The integer 4 adds: 1 plus 4 is 5. The integer 3 subtracts: 5 minus 3 is 2. The integer 2 multiplies: 2 times 2 is 4. The integer 1 divides: 4 divided by 1 is 4. The answer is 4.

The constant time follow-up does not come from this rule. Each step depends on the rounded value before it, so no simple formula is visible. With n at most 5000, the loop is already instant, and the interview can move on from there.
