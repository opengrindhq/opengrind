## Pattern

Several stacks share one pool of slots. Each slot remembers which slot comes after it, so every stack is a chain of slots, and so are the free slots.

## Key insight

Every slot is on exactly one chain: the free chain, or one stack's. A push moves the first free slot to the front of a stack's chain. A pop moves a stack's first slot to the front of the free chain. Only the fronts change, so nothing is ever scanned.

## Questions that lead there

1. Show `question`. Which operations are pops, and what does each one record?
2. How would you split one array between three stacks? Show `blocks`, then step through it. What is lost, and how many slots are free at that moment?
3. So any stack may use any free slot. After a few pushes, what two things are now hard to find?
4. You could scan the array for them. What does that cost for 100,000 operations?
5. When you push a value, what do you know about the slot below that the later pop will need?
6. When a pop empties a slot, what do you know that a later push will need?
7. What one extra number for each slot could hold the first answer? What could the same number mean while the slot is free?
8. Show `chain` at its start. Where does the free chain begin and end? What says that a stack is empty?
9. Step through `chain`. Before each step, ask which slot will move, and from which chain to which.
10. Stop after the first pop. Which slot will the next push take, and why?
11. In a push, which numbers change? Which one must you read before you write over it?
12. What does one operation cost now? What does the whole list cost?

## Traps

- **A fixed block for each stack.** Ask: "One stack gets every push. What happens to the other two blocks?" Let them run `fixed-split-trap`.
- **Linking the new slot to the old top before moving free.** Ask: "After this line, how do you find the second free slot?" Let them run `example-2`.
- **Giving a popped slot back before reading what was below it.** Ask: "Where does the arrow of this slot lead now? Where did it lead before?" Let them run `example-4`.
- **Popping an empty stack without checking.** Ask: "What does top hold when a stack has nothing?" Let them run `example-3`.
- **Taking slot 0 for an empty stack.** Slot 0 is a real slot, so only -1 can mean empty. Let them run `zero-pops`.
- **Never giving a popped slot back.** No test catches this, because there is a slot for every operation. Ask: "What if the array had room for only ten values?"

## Prerequisites

- A stack: the last value pushed is the first one popped.
- Arrays whose numbers are positions in another array.
