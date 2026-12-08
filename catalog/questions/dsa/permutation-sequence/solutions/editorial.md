## List every arrangement

Generate all n! arrangements of the digits in sorted order, join each one into a string, and return the one at index `k - 1`. The list is correct, but for n = 9 it holds 362,880 strings of nine digits. That is O(n · n!) time and space.

## Step to the next arrangement

Start from `1 2 ... n`. Each step turns the current arrangement into the next one in sorted order. Doing that `k - 1` times lands on position `k`. Each step is cheap, O(n), but k can be as large as n!, so the total is O(k · n) time and O(n) space.

## Pick each digit by its block

Look at the arrangements that start with the smallest remaining digit. There are `(m - 1)!` of them when `m` digits are left, and they all come before any arrangement that starts with a bigger digit. So the position, counted from zero, divided by `(m - 1)!` says which digit comes first. The remainder is the position inside that block, and the same rule picks the next digit.

Walk through `n = 4, k = 2`. Work with the zero-based position `k - 1 = 1`.

- Four digits left, blocks of `3! = 6`. `1 // 6 = 0`, so take the first digit, 1. The remainder is 1.
- Three digits left, blocks of `2! = 2`. `1 // 2 = 0`, so take the first of 2, 3, 4, which is 2. The remainder is 1.
- Two digits left, blocks of `1! = 1`. `1 // 1 = 1`, so take the second of 3, 4, which is 4. The remainder is 0.
- One digit left, 3. The answer is 1243.

Each digit is picked with one division and one removal from a list of at most nine digits, so the time is O(n²) and the space is O(n). The fast answer is cheap because the blocks are the same size, so the position alone decides each digit.
