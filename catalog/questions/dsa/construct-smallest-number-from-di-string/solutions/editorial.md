## Try digits in order and backtrack

Fill the answer one position at a time. At each step, try the smallest digit that is still unused and fits the letter before it. If no digit fits, take back the last digit and try the next one.

Because the digits are tried from smallest to largest, the first complete answer is the smallest one. The search can wander into many dead ends, though, so the worst case is O(n!) time and O(n) space. With at most nine digits it is still fast.

## Hold digits until the pattern rises

Look at what a run of `D` letters asks for. Inside the run, each digit must be smaller than the one before. The smallest digit still free should therefore start the run, and the rest must fall after it.

So walk the positions, pushing the digits 1 to n+1 onto a pile in order. Whenever the letter is `I`, and once after the last letter, pop the whole pile onto the answer. Popping gives the digits in reverse, which is the falling run you need.

Take the pattern `I, D, D, I, I` (length 5, so digits 1 to 6). Each row is one position: push its digit, then release the pile if its letter is `I`, or if it is the end of the string.

| Position | Letter | Pile after push | Released | Answer so far |
|---|---|---|---|---|
| 0 | I | [1] | 1 | 1 |
| 1 | D | [2] | | 1 |
| 2 | D | [2, 3] | | 1 |
| 3 | I | [2, 3, 4] | 4, 3, 2 | 1432 |
| 4 | I | [5] | 5 | 14325 |
| end | | [6] | 6 | 143256 |

Each digit is pushed once and popped once, so the time is O(n) and the space is O(n).
