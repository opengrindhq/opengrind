## Check every number

Go through every number from 0 to n. Split it into digits and check that each neighbouring pair differs by exactly 1, then keep the ones that pass. This is correct and easy to get right. But with n near a billion there are a billion numbers to check, each with several digits to compare. Time is O(n log n), and the extra space is O(1) beyond the answer.

## Grow the numbers digit by digit

A jumping number is a shorter jumping number with one more digit on its right, and that digit must differ by exactly 1 from the last digit. So start a queue with 0 to 9. Pop the front number. If it is above n, stop: the starting digits may exceed n, and the queue stays in order. Otherwise keep it and push each valid extension, the last digit minus 1 or plus 1, provided the result is at most n. Zero gets no extensions, because 0 followed by 1 would just be the number 1 again.

The output is already sorted. Every child is bigger than its parent, and the children of a smaller number all lie below the children of a larger one, since they sit between 10 times the parent and 10 times the parent plus 9. So the queue stays in order and no sort is needed. Each jumping number is pushed once: time O(K) and space O(K), where K is the number of answers.

Walkthrough with n = 30. The queue starts as 0 to 9. Pop 0 and keep it. Pop 1, keep it, and push 10 and 12. Pop 2, keep it, and push 21 and 23. Pop 3 to 9 and keep each one. Their children, such as 32, 34 and up to 98, are all above 30, so nothing is pushed. The queue now holds 10, 12, 21 and 23. Pop each, keep it, and push nothing, since their children are above 30. The queue is empty. The answer is 0 to 9, then 10, 12, 21 and 23.
