## Search for the smallest unmarked value each round

Each round, scan the whole array for the smallest unmarked position. On a tie, keep the left-most one. Score its value, then mark it and its neighbours. Repeat until every position is marked.

The rule is applied exactly as stated, so the answer is right. But every round is a fresh scan, and there can be about n / 2 rounds. That is O(n²) time for n positions, with O(n) space for the marks.

## Walk the positions in value order and skip the marked ones

The picks happen in a fixed order. Sort the positions by value, breaking ties by position. Then walk that order once.

Marking never brings a position back. So when the walk reaches a position, either it is already marked and must be skipped, or it is the smallest unmarked position left. That is exactly the one the rule would pick next. Score it, mark it and its neighbours, and move on.

Walk through the second example, `[6, 1, 8, 2, 9]`. In value order the positions are 1 (the 1), 3 (the 2), 0 (the 6), 2 (the 8) and 4 (the 9).

- Position 1 is unmarked: score 1, and it marks positions 0, 1 and 2.
- Position 3 is unmarked: score 1 + 2 = 3, and it marks positions 2, 3 and 4.
- Positions 0, 2 and 4 are marked, so they are skipped.

The score is 3. Sorting costs O(n log n), and the walk is linear, so the total is O(n log n) time and O(n) space.
