A library runs reading circles. Each row of `reading_circles` is one circle the library offers. Each row of `circle_joins` is one reader joining one circle, and a reader joins a given circle at most once. Every `circle_name` in `circle_joins` is a circle in `reading_circles`. No column is ever NULL. A circle with no rows in `circle_joins` has no readers yet.

Count the readers of each circle that has at least one reader. Among those circles, find the highest count and the lowest count. A circle is returned only when its count is strictly between those two numbers. A circle whose count equals the highest count, or equals the lowest count, is not returned, even when several circles share that count. Circles with no readers are never counted, so they never set the lowest count. If the circles with readers all have the same count, or there are only one or two of them, nothing is returned.

Return the `circle_name` of every circle that is returned.

## Output

One column, `circle_name`, with one row for each returned circle. The rows can come in any order. If no circle qualifies, there are no rows.
