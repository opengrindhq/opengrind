## Square everything, then sort

Square each number, then sort the squares. This is correct, and it is the first thing most people write. Sorting takes O(n log n) time and O(n) space. For the limit of 10,000 numbers that is fast enough to pass, but the question asks for a linear method, and the sort ignores the order the input already has.

## Fill from the back

The input is sorted, so its numbers grow in size toward both ends from the middle. A negative number near the front has a large square, and so does a large positive number near the back. The largest square is therefore always at one of the two ends.

Put one pointer at the front and one at the back. Compare the two squares, and place the larger one at the last free position of the answer. Move the pointer you used inward. Fill the answer from the back, one position each step, until every position is filled.

Take `-5, -2, 0, 1, 6`. The squares at the ends are 25 and 36, so 36 goes at the back. Next are 25 and 1, so 25 goes next. Then 4 and 1, so 4 goes next. Then 1 and 0, so 1 goes next. The last square is 0. The answer is 0, 1, 4, 25, 36.

Each number is looked at once, so the time is O(n). The answer needs its own list, so the space is O(n).
