## Try each mark in order

Each question mark is a free choice between `0` and `1`, and the choices do not affect each other. So the answers are every way of filling the marks. Walk the string from left to right. Fixed characters are copied as they are. At a question mark, try `0` first, finish every answer that follows from it, then try `1`.

Trying `0` before `1` at each mark, from left to right, produces the answers already in sorted order, so nothing has to be sorted at the end.

Walkthrough on `1?0?`:

- The first mark gets 0. The second mark gets 0, giving 1000. The second mark gets 1, giving 1001.
- The first mark gets 1. The second mark gets 0, giving 1100. The second mark gets 1, giving 1101.

Four answers, in order.

Each branch must put its question mark back before the loop moves on, so the next branch starts from the original choice point and not from a stale digit.

Complexity: with k question marks there are 2 to the power of k answers, and each one takes O(n) to build. Time is `O(2^k * n)`. Space is `O(n)` for the working copy and the recursion depth, not counting the output itself. With at most 14 marks, that is at most 16384 answers of at most 30 characters each, which is small.

Two tempting mistakes to avoid: counting in binary with the lowest bit on the left gives the right strings in the wrong order, and leaving a choice in place after its branch loses answers.
