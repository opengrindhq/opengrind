## Try every start

Take each letter as the start of a stretch. Extend the stretch to the right, one letter at a time, and keep track of the letters seen. Stop as soon as a third different letter shows up, and record the length of each valid stretch. The best one is the answer.

This is correct, because every stretch gets checked. But there are about n times n over two stretches to look at, so a string of 100,000 letters that holds long runs of two letters takes far too long. Time is O(n^2), space is O(1), since the set never holds more than three letters.

## Slide a window

Keep one window, from `left` to `right`, and a count of each letter inside it. Each step, add the letter at `right` to the counts. If more than two letters are now in the window, move `left` forward, removing one letter at a time, until only two are left. Then record the window's length.

The window only ever grows on the right and shrinks on the left, so each letter enters once and leaves at most once. Time is O(n). Space is O(1), since the counts hold at most three letters.

Take `eceba`. The window grows, then shrinks as needed:

| Right letter | Window after shrinking | Best so far |
|---|---|---|
| e (index 0) | `e` | 1 |
| c (index 1) | `ec` | 2 |
| e (index 2) | `ece` | 3 |
| b (index 3) | `eb` (drops `e`, then `c`) | 3 |
| a (index 4) | `ba` (drops `e`) | 3 |

The answer is 3.
