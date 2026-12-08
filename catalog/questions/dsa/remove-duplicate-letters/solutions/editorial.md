## Try the orders of the letters in dictionary order

Every valid answer uses each distinct letter exactly once, so the only open question is the order of those letters. Generate the arrangements of the distinct letters in dictionary order, and for each one check whether it appears in the string in that order. The first arrangement that does is the answer. This is correct, but with 26 distinct letters there are 26! arrangements to consider in the worst case, so the time is O(k! · n), for k distinct letters.

## Keep a stack that drops bigger letters only when they return

Record the last position of each letter first. Then walk the string once, keeping a stack of the letters in the answer so far. Skip a letter that is already on the stack. Otherwise, while the top of the stack is bigger than the new letter and the top letter appears again later, pop it. Then push the new letter.

Popping is safe only when the popped letter has a copy ahead. That copy will be pushed later, and it is still free to take its place in the order.

Walk through `dbcbdca`. The last positions are d at 4, b at 3, c at 5 and a at 6.

| Letter | Stack before | Action | Stack after |
|---|---|---|---|
| d | (empty) | push | d |
| b | d | d is bigger and appears later at 4, so pop it; push b | b |
| c | b | b is smaller, push | b, c |
| b | b, c | b is already on the stack, skip | b, c |
| d | b, c | c is smaller, push | b, c, d |
| c | b, c, d | c is already on the stack, skip | b, c, d |
| a | b, c, d | d is bigger but its last position is 4, which is behind us, so it stays; push | b, c, d, a |

The answer is `bcda`. Each letter is pushed once and popped at most once, so time is O(n), and the stack holds at most 26 letters.
