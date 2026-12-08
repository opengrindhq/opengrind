## Remember every value

Follow the chain from `n`. Each round replaces the number with the sum of the squares of its digits. Write each value down. If the chain reaches `1`, the number is happy. If a value shows up a second time, the chain is going round a loop and will never reach `1`, so the answer is false.

This is correct, and it is short to write. Each value is a sum of digit squares, so it stays small and the chain settles into a loop quickly. For `n = 7` the values are 7, 49, 97, 130, 10 and then 1. The answer is true.

The cost is the list of values. After the first round every value is at most 730 (ten digits, so at most 1 + 9 × 81), so the list stays short. Time is O(log n) for the digits of n, plus a bounded number of rounds. Space is O(1), though it is still a stored list.

## Fast and slow walkers

Keep two walkers on the chain. The slow one moves one step each round, and the fast one moves two. If the chain reaches `1`, the fast walker gets there first, and the answer is true. If the chain loops, the fast walker laps round and meets the slow one at some value other than `1`, and the answer is false.

For `n = 4` the slow walker starts at 4 and the fast one at 16. They meet at 20 after seven rounds. The value is not 1, so the answer is false.

This needs only two numbers and no stored list. Space is O(1), and time is the same as before, O(log n), because the chain is short.
