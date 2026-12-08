The answer is the longest run that has at most k different characters. A run that works stays working when it is shortened, and that is what lets a moving window find it.

## Check every substring

Pick a start, try every end after it, and count the distinct characters in between. Keep the longest run that passes. Trying every pair of ends is correct, since every run is checked. It is slow: with n characters there are about n squared runs, and each check takes up to n more steps. That is O(n^3) in the worst case.

## Slide a window

Keep a window from `left` to `right` and a count of each character inside it. Move `right` one step to the right and add its character. While the window holds more than k distinct characters, remove the character at `left`, lower its count, and move `left` on. A count that reaches zero is removed from the map, so the map's size is always the number of distinct characters. After each step, the window is the longest valid run that ends at `right`, so record its length.

Each character enters and leaves the window once, so the time is O(n). The map holds at most k + 1 entries, so the space is O(k).

Walk-through with `aabbbcdd` and k = 2. The window grows over `aabbb`, which has two distinct characters, and its length 5 is recorded. Adding `c` makes three, so `left` moves past both `a` characters and the window becomes `bbbc`. The best stays 5.

Two bugs to avoid: keeping zero counts in the map, and forgetting that a run can start inside an old window.
