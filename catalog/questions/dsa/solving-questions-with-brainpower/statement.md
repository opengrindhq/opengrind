An exam has questions that you must go through in order, from the first to the last. Question `i` is given as `[points_i, brainpower_i]`.

For each question you either solve it or skip it:

- Solving question `i` earns `points_i` points. It then blocks the next `brainpower_i` questions, so you cannot solve them. You move on to the question after those.
- Skipping question `i` earns nothing, and you move on to the next question.

Return the most points you can earn.

## Constraints

- `1 <= questions.length <= 10^5`
- `questions[i].length == 2`
- `1 <= points_i, brainpower_i <= 10^5`
