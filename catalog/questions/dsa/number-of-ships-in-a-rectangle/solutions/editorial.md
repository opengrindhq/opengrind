## Ask about each point

Ask `hasShips` about every single point in the rectangle, and count the points that answer true. This is correct, because each ship sits on exactly one point. But a rectangle of 1000 by 1000 has a million points, and the limit is 400 questions. O(area) questions, which is too many.

## Split into four and recurse

Ask about the whole rectangle first. If the answer is no, there are no ships inside, and the count is 0. If the rectangle is a single point and the answer is yes, the count is 1. Otherwise, cut it at the middle column and the middle row. That makes four smaller rectangles. Together they cover the original exactly, with no point in two of them. Count each part the same way and add the four results.

Most parts are empty, so the search skips them with a single question. With at most 10 ships, only a few parts are non-empty at each depth of the cut, and the coordinates go up to 1000, so about ten levels of cutting are needed. The total number of questions stays under about 350, inside the limit of 400. O(k * log C) questions, where k is the number of ships and C is the largest coordinate.

On the first example, the rectangle from `(1, 0)` to `(6, 6)` holds the ships at `(2, 5)`, `(7, 1)`, `(4, 4)` and `(9, 9)`. The first question is yes. The middle column is 3 and the middle row is 3. The lower-left part, columns 1 to 3 and rows 0 to 3, is empty. The lower-right part, columns 4 to 6 and rows 0 to 3, is empty too, since the ship at column 7 lies outside the rectangle. The upper-left part (columns 1 to 3, rows 4 to 6) holds `(2, 5)`, and the upper-right part (columns 4 to 6, rows 4 to 6) holds `(4, 4)`. Each of those ends at one ship, so the total is 2.
