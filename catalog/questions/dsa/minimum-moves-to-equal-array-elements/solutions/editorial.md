## Play the moves one at a time

Each move leaves one element out and adds 1 to the others. Keep making moves, always leaving out a largest element, until every element is equal. Count the moves.

This is correct, because each move is a legal move. But the gaps can be about two billion, and each move touches every element, so it is O(n · moves) time. It is far too slow for large inputs. The space is O(n) for a copy of the array.

## Measure each element above the smallest

Look at a move from the point of view of one element. Leaving an element out is the same as making it fall one step behind all the others. So every move closes exactly one unit of gap between the left-out element and the rest.

The smallest element never has to fall, because nothing is below it. Every other element must fall until it meets the smallest one. Its distance above the smallest value is the number of moves it needs to fall, so the answer is the sum of those distances. That sum equals `sum(nums) - n * min(nums)`.

On the first example, `nums = [5, 9, 2, 7]`, the smallest value is 2. The distances above it are 3, 7, 0 and 5. Their total is 15.

It takes one pass to find the sum and the smallest value, so the time is O(n). The space is O(1).
