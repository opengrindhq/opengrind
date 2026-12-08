## Count the copies of each value

Two numbers can only pair with an equal number, so each value can be handled on its own. Suppose a value appears `c` times. Its copies pair off in twos, giving `c // 2` pairs. If `c` is odd, one copy is left over, which is `c % 2`. Add those up over all values and the answer is complete.

The order of the list does not matter, so there is no need to sort or scan for neighbours.

With at most 100 numbers, even a slower method that searches for a partner each time would finish fast. This method is the clean one: one pass to tally, then one pass over the tallies. The time is O(n), and the space is O(n) for the tallies. The values here are between 0 and 100, so an array of 101 counters would also work.

Take `nums = [4, 4, 4, 7, 8, 8, 9]`:

| Value | Copies | Pairs | Left over |
|---|---|---|---|
| 4 | 3 | 1 | 1 |
| 7 | 1 | 0 | 1 |
| 8 | 2 | 1 | 0 |
| 9 | 1 | 0 | 1 |

The pairs add up to 2 and the leftovers add up to 3, so the answer is `[2, 3]`.
