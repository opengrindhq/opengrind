## Try every painting

Walk the houses in order. For the first house, try every color. For each later house, try every color except the one used by the house before, and add its cost to the rest of the painting that follows. Keep the cheapest full painting. This is correct, but the number of paintings grows like k to the power n. With 100 houses and 20 colors, that is far too many.

## Compare every pair of colors

Only the previous house matters. Keep one total for each color: the cheapest way to paint the houses so far, if the last house has that color. For the next house, the total for color `c` is its cost plus the cheapest total among the other colors. Take the minimum over the other colors directly. This is O(n × k × k) time and O(k) space. It is fast enough at 100 houses and 20 colors, but it does more work than needed.

## Keep the two cheapest totals

The comparison over other colors can be done faster. Among the totals for the previous house, keep two numbers: the cheapest total, and the cheapest total of any other color. Keep also the color of the cheapest one.

For each color of the next house, the best total from the previous house is:

- the cheapest total, if that total came from a different color, or
- the second cheapest total, if the cheapest came from the same color.

Add the house's cost to that. After the row, find the new cheapest and second cheapest totals. Each row takes one pass over the colors, so the whole job is O(n × k) time and O(k) space.

Take the first example, `[[1, 5, 3], [2, 9, 4]]`. After house 0, the totals are 1, 5 and 3, so the cheapest is 1 in color 0 and the second cheapest is 3. For house 1, color 0 has cost 2 and cannot use the cheapest total, so it uses 3 and gets 5. Color 1 has cost 9 and uses 1, for 10. Color 2 has cost 4 and uses 1, for 5. The cheapest is 5.
