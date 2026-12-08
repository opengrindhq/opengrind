## Try every starting point

For each starting index, extend the stretch to the right while it holds at most k zeros. Keep the longest one seen. This is correct for every list. In the worst case each start runs almost to the end of the list, so the time is O(n^2), with O(1) extra space. That is far too slow for 100,000 elements when most of them are ones.

## Slide a window

Keep one stretch, the window, with a left end and a right end. Move the right end forward one element at a time and count the zeros inside. Whenever the count is more than k, move the left end forward until the count is k or fewer. The window is always the longest valid stretch that ends at the right end.

Take `nums = [0, 1, 1, 0, 1, 1, 1, 0]` with `k = 1`. The window grows to indices 0 to 3, which holds two zeros. Moving the left end past index 0 leaves one zero, so the window is indices 1 to 3. It then grows to indices 1 to 6, which holds one zero and has length 6. At index 7 another zero arrives. The left end moves past the zero at index 3, and the window is indices 4 to 7, length 4. The best is 6.

Each index enters the window once and leaves it at most once. The time is O(n) and the extra space is O(1).
