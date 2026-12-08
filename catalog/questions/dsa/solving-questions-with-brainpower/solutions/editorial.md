## Try every solve-or-skip choice

Walk the questions in order. At each question, try skipping it and move to the next one. Then try solving it, which earns its points and moves past the questions it blocks. Keep the better total from each branch.

This is correct, since every plan is a sequence of skip and solve choices. But each question doubles the number of plans, so the time is O(2^n). With 100,000 questions it cannot finish.

## Best score from each position, computed backwards

Let `best[i]` be the most points you can still earn from question `i` onward. Then `best[n]` is 0, because nothing is left. For each question, from the last one to the first, there are two options:

- Skip it, which gives `best[i + 1]`.
- Solve it, which gives `points_i + best[i + brainpower_i + 1]`. The index is capped at `n`, since a solve near the end blocks only the questions that exist.

Take the larger of the two. The answer is `best[0]`.

On the first example, `[[5, 1], [3, 2], [7, 1], [2, 4], [6, 1]]`, the values from the end are 6, 6, 13, 13, 18. Solving the first question gives 5 + 13 = 18, which beats skipping it.

This takes O(n) time and O(n) space, and the totals need a 64-bit integer.
