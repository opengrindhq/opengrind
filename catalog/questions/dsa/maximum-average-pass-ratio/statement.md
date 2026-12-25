A school has several classes, and each will sit a final exam. `classes[i] = [pass_i, total_i]` means that class `i` has `total_i` students, and `pass_i` of them will pass.

The pass ratio of a class is `pass_i / total_i`. There are also `extra_students` more students, and each of them will pass whichever class they join. Each one must join exactly one class, and a class can take any number of them. A student who joins raises both the class's pass count and its total by one.

Place the extra students so that the average of all the classes' pass ratios is as large as possible. Return that average. An answer within 10^-5 of the true value is accepted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= classes.length <= 10^5`
- Each `classes[i]` has two entries, `pass_i` then `total_i`
- `1 <= pass_i <= total_i <= 10^5`
- `1 <= extra_students <= 10^5`
