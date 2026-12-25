A binary watch shows the time with lights instead of digits. The hour side has four lights, worth 1, 2, 4 and 8. The minute side has six lights, worth 1, 2, 4, 8, 16 and 32. Each side reads as the sum of its lit lights.

<figure data-figure="question"></figure>

The hour goes from 0 to 11, and the minute from 0 to 59. The watch does not show AM or PM. Lights that add up to a larger hour or minute are not a time.

You are given `turned_on`, the number of lights that are on, counting both sides. Return every time the watch could be showing, in any order. If there is none, return an empty list.

Write each time as the hour, a colon, and the minute. The hour has no leading zero, and the minute always has two digits: `1:05`, never `01:05` or `1:5`.

## Constraints

- `0 <= turned_on <= 10`
