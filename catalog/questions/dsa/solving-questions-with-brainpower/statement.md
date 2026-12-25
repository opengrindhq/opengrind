An exam has questions that you go through in order, from the first to the last. Question `i` is given as `[points_i, brainpower_i]`.

For each question, you either solve it or skip it:

- Solving question `i` earns `points_i` points and blocks the next `brainpower_i` questions, so you can't solve those. If fewer questions are left, it blocks all of them.
- Skipping question `i` earns nothing and blocks nothing.

<figure data-figure="question"></figure>

Return the most points you can earn.

## Constraints

- `1 <= questions.length <= 10^5`
- `questions[i].length == 2`
- `1 <= points_i, brainpower_i <= 10^5`
