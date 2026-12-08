## Scan each window

The direct method finds the largest number of every window. It is correct, but each of the `n - k + 1` windows is scanned from start to end, so the time is O(n × k). With a window of 50,000 over 100,000 numbers that is about 2.5 billion comparisons.

## Keep a heap of candidates

A max-heap of `(value, index)` pairs always gives the largest value seen so far. When a window moves, push the new number. Then pop the top while its index has left the window. The top is the answer. Each number is pushed and popped at most once, so the time is O(n log n) and the space is O(n).

## Keep a monotonic deque of indices

Store indices in a deque so that their values decrease from front to back. When a new number arrives, pop the back while its value is no larger than the new number. A later, bigger number beats those smaller ones while both stay in the window, so they can never be the answer. Then add the new index at the back.

Before reading the answer, drop the front index if it has left the window. The front is the largest value in the window.

Take `[2, 7, 4, 1, 6]` with `k = 2`. Index 0 goes in, so the deque is `[0]`. Index 1 (value 7) removes index 0, so the deque is `[1]`, and the first answer is 7. Index 2 (value 4) joins behind it, so the deque is `[1, 2]` and the answer is 7. Index 3 (value 1) makes index 1 leave the window, so the deque is `[2, 3]` and the answer is 4. Index 4 (value 6) makes index 2 leave, removes index 3 for being smaller, and leaves the deque as `[4]`. The answer is 6. The result is `[7, 7, 4, 6]`.

Each index enters and leaves the deque once, so the time is O(n). The deque holds at most k indices, so the extra space is O(k).
