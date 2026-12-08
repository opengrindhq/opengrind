## Set the top aside, sort the rest, put it back

Take the top value off the stack and set it aside. Sort the rest of the stack first, using the same method. That is a smaller copy of the same problem, so the recursion works down to an empty stack, which is already sorted.

Now the set-aside value has to go back in the right place. In the sorted rest, the smallest value is on top. If the top is at least the set-aside value, push the value on: it belongs there. If not, the top is smaller, so remove it, insert the value into what remains, and push the removed top back. That top was the smallest of the rest, so every value under it is at least as large, and the order holds.

On the first example, the stack has 3 at the bottom, then 1, then 2 on top:

1. Remove 2. Sort the stack 3, 1.
2. Remove 1. Sort the stack 3.
3. Remove 3. The empty stack is sorted, so push 3. The stack is 3.
4. Insert 1. The top 3 is at least 1, so push 1. The stack is 3, 1.
5. Insert 2. The top 1 is smaller, so remove it. Insert 2 into the stack 3: the top 3 is at least 2, so push 2 to get 3, 2. Push 1 back. The stack is 3, 2, 1.

Each insert may walk down past every smaller value, and there are n of them, so the time is O(n^2). The recursion goes O(n) calls deep, so the extra space is O(n) for the call depth. The values themselves stay in the one stack, and no other data structure is used.
