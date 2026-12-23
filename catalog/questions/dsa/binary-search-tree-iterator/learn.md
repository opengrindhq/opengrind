## Pattern

An in-order walk that pauses between calls, with a stack holding the nodes still waiting.

## Key insight

To carry on from where it stopped, the walk only needs the nodes it passed going left and hasn't returned. The last one passed is always the next value up.

## Questions that lead there

1. Show `question`. Which value must come out first, and how do you walk to it from the root?
2. For any node, which values come before it in sorted order, and which come after?
3. What is the simplest iterator you could build from that? Show `write-all`, then step through it.
4. The caller has asked for nothing yet. How much is stored by then?
5. Suppose you stop at the smallest value. Which nodes did you pass, and which of them comes next?
6. The last node passed is the first one needed. What keeps things in that order?
7. You return a node that has a right child. Where is the next value up, and how do you reach it?
8. Show `paused-walk`, then step through it. Before each call, which value will come out?
9. One call can put several nodes on the stack. How many times does each node go on in all?

## Traps

- **Forgetting the right side.** Ask where the values on the right go after a node is returned. Show the right-side-lost picture, then let them run `right-spine-trap`.
- **Returning the root first.** Ask which value a walk returns first if it takes each node before its left side. Let them run `preorder-trap`.
- **Putting only the right child on.** Ask what happens when the right child has a left child of its own. Step through the paused-walk picture to the call that returns the root.
- **Calling every next constant time.** One call can go down a long left path. Ask for the total over all the calls.

## Prerequisites

- What a binary search tree is, and its left and right subtrees.
- An in-order walk of a binary tree.
- A stack: the last item put on comes off first.
