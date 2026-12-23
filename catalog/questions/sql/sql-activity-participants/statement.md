A library runs reading circles. Each row of `reading_circles` is one circle, and circle names are unique. Each row of `circle_joins` is one reader joining one circle. A reader joins a given circle at most once, and every `circle_name` in `circle_joins` is also in `reading_circles`. No column is ever NULL.

A circle's count is the number of readers who joined it. A circle that nobody has joined is not counted, so it is never returned and never sets the lowest count.

Return every counted circle whose count is strictly between the lowest and the highest count of all counted circles. A circle level with either end is not returned, even when several circles share that count. If no circle qualifies, return no rows.

## Output

One column, `circle_name`, with one row for each returned circle. The rows can come in any order.
