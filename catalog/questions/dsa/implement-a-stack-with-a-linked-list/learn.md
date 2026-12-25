## Pattern

A collection that is changed and read at one end only, kept at the end that needs no walk.

## Key insight

A stack adds, removes and reads at its top. In a linked list, with only `head` kept, the first node is the only one you reach without a walk. So make the first node the top. A push puts a new node in front of it, and a pop moves `head` along one link.

## Questions that lead there

1. Show `question`. After the two pushes and the pop, which value is left, and why that one?
2. Suppose each new value goes in at the end of the list. Show `walk-end`, then step to `push(7)`. How did the call find the last node?
3. Step to `pop()` in `walk-end`. Why does the walk stop one node early?
4. With a thousand values on the stack, how many nodes would each call pass?
5. Which node can you reach with no walk at all? What if that node were the top?
6. Show `one-step`, then step to `push(7)`. Which link is made, and where does `head` go?
7. Step to `pop()` in `one-step`. Why is 3 the right top now?
8. How can `size` answer without walking? Which calls must change `count`?
9. Show `empty-stack`, then step to the first `pop()`. What would go wrong without the check?
10. What if you add at one end and take from the other? Show `two-ends`, then step to `pop()`. Which value should have left?

## Traps

- **Taking from the other end.** That gives back the oldest value, as a queue does. Ask: "Which value was pushed last, and which one left?" Let them run `trap-fifo`.
- **Keeping a copy of the top.** Ask: "After a pop, who updates the copy?" Let them run `trap-stale-top`.
- **Counting a pop that did nothing.** Ask: "What is the size after you pop an empty stack?" Let them run `pop-an-empty-stack`.
- **Forgetting the count on a pop.** Let them run `size-after-pops`.
- **Treating a value of 0 as an empty stack.** Ask: "Is there a node, or is its value 0?" Let them run `zero-and-repeats` if top has the slip, or `example-2` if pop has it.

## Prerequisites

- Singly linked nodes: a value and a link to the next node.
- Writing a class whose calls share fields.
- What constant time per call means.
