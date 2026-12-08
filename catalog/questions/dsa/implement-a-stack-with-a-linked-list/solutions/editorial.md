## Walk the list on every call

Keep the values in a singly linked list. The bottom of the stack is the first node, and the top is the last node. Push walks to the end and adds a node. Top and pop walk to the end too, and pop stops one node short so it can cut the last node off. Size counts the nodes.

This is correct and easy to follow. Each operation walks past every value in the stack, so it takes time proportional to the stack size. Over a hundred thousand calls the walks add up to far too much. Time is O(n) per operation, and space is O(n).

## Push and pop at the front

Keep one pointer to the first node, and let that node hold the top value. Push creates a node that points at the current first node, then moves the pointer to the new node. Pop moves the pointer to the next node, and only when the stack is not empty. Top reads the first node, or returns -1 if there is none. A counter tracks the size, so size does not need a walk.

Each operation changes only the pointer and the counter, so each takes constant time. Space is O(n) for the nodes.

## Walk through example 1

Take the calls push 3, push 7, top, pop, top, size, is_empty.

Push 3 makes the first node hold 3. Push 7 makes a new first node that holds 7 and points at the 3. Top reads 7. Pop moves the pointer to the node holding 3, and the count drops to 1. Top now reads 3, size reads 1, and is_empty is false.
