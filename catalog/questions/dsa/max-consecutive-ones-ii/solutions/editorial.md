## Extend a run from every start

Take each starting position in turn. From it, move right and count ones, allowing one zero to be flipped. Stop when a second zero appears, and keep the longest length seen.

This is correct, because every best run starts somewhere. But a long stretch of ones is walked again from each of its starts. On 100,000 ones the walk does about 5 billion steps. It costs O(n^2) time and O(1) space.

## Keep a window with at most one zero

Keep a window with a left end and a right end. The right end moves forward one position at a time. Count the zeros inside the window. When that count goes above one, move the left end forward until the window has one zero again. After each move of the right end, the window is the longest valid run that ends there. Keep the largest size seen.

Each end moves forward across the list only once, so the walk takes O(n) time and O(1) space.

## Walk through example 1

The list is 1, 0, 1, 1, 0. The window grows to positions 0 and 1, with one zero. Adding positions 2 and 3 keeps one zero, so the window is positions 0 to 3, size 4. Position 4 is a second zero, so the left end moves past position 0, then past the zero at position 1. The window is then positions 2 to 4, size 3. The best size seen is 4.
