## Recursion that joins lists as it goes

The order is a node's value, then the full preorder of each child in turn. So write that down: return `[root.val]`, and for each child add its preorder to the end of the result. The empty tree returns an empty list.

This is correct. But every join builds a new list, copying everything collected so far. A tree that is wide at the top copies a long list again and again. Worst case is O(n²) time. At 10,000 nodes that is still tolerable, so it is a fine first answer.

## Recursion that appends to one list

Keep one shared list. Visit a node by appending its value to the list, then visiting each child in order. Each node is handled once, so the time is O(n). The recursion depth equals the height, so the call stack holds O(h) frames.

## Stack of nodes still to visit (optimal)

Put the root on a stack. Pop a node, record its value, and push its children. A stack gives back the last item pushed, so push the children from right to left: the leftmost child is then on top and comes out next. Its children go on top of it, so its whole subtree is finished before the next sibling is popped.

Take the first example, with 10 at the root, children 20 and 30, and 40 under 20:

- Pop 10. Record 10. Push 30, then 20. The stack is `[30, 20]`.
- Pop 20. Record 20. Push 40. The stack is `[30, 40]`.
- Pop 40. Record 40. Nothing to push.
- Pop 30. Record 30.

The answer is 10, 20, 40, 30. Time is O(n), since each node is pushed and popped once. Space is the stack, which holds the waiting siblings along one path. A node with many children puts them all on at once, so the worst case is O(n).
