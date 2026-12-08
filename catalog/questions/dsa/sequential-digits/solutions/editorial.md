## Check every number in the range

Read each number from `low` to `high`, split it into digits, and check that every digit is one more than the digit before it. Keep the numbers that pass.

This is correct, but the range can hold a billion numbers. Each check costs up to nine steps, so this is O((high - low) × d) time, where d is the number of digits, and O(answer) space for the result. It is far too slow at the limits.

## Build the candidates

A number with sequential digits is fixed by two things: its first digit and how many digits it has. The first digit is 1 to 9, and the run of digits must not pass 9. That gives 45 numbers in all (the 9 one-digit ones are below `low`, so only 36 can ever fit), so we can list every candidate without reading the input.

Build each candidate once and keep the ones between `low` and `high`. Go through the lengths in increasing order, and the first digits in increasing order within each length. A longer number is always bigger than a shorter one, so the output is already sorted.

Take `low = 200` and `high = 250`. The candidates of length three are 123, 234, 345, and so on. Only 234 lies between 200 and 250. The others are either below 200 or above 250, so they are skipped.

This is O(1) time, since there are only 45 candidates of at most nine digits each, and O(answer) space for the result.
