A school has several classes. Each entry `classes[i] = [pass_i, total_i]` says that class `i` has `total_i` students enrolled, and `pass_i` of them will pass the final exam.

The pass ratio of a class is `pass_i / total_i`. You also have `extra_students` strong students, each certain to pass whichever class they join. Each of them must be assigned to exactly one class, and a class may take any number of them. Assigning a student raises that class's pass count and its total count by one.

The average pass ratio is the mean of the pass ratios of all the classes. Make the assignments that give the largest possible average, and return that average. Answers within 10^-5 of the true value are accepted.

## Constraints

- `1 <= classes.length <= 10^5`
- Each `classes[i]` has two entries, `pass_i` then `total_i`
- `1 <= pass_i <= total_i <= 10^5`
- `1 <= extra_students <= 10^5`
