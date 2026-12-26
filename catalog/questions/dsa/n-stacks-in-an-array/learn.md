## Pattern

Many stacks share one pool of slots. Each slot remembers which slot comes after it, so every stack is a chain of slots, and so are the free slots.

## Key insight

Every slot is on exactly one chain: the free chain, or one stack's. A push moves the first free slot to the front of a stack's chain. A pop moves a stack's first slot to the front of the free chain. Both work at the front only, so nothing is ever scanned.

## Questions that lead there

1. Show `question`. What does each call return? Which calls leave a slot free again?
2. What is the least each slot must remember, so that you can find the top of any stack with a scan?
3. Show `scan`, then step through it. How many slots does `pop` read, and why can't it stop early?
4. There are 1,000 slots and 100,000 calls. What does that cost?
5. When a pop empties a slot, what do you know at that moment that the next push will scan for?
6. When you push onto a stack that has a top already, what will the later pop need to know about the slot below?
7. What one extra number per slot could hold that answer? What could the same number mean while the slot is free?
8. Show `chain`, then step through it. Stop after the first pop. Which slot will the last push take, and why?
9. In the same picture, which chain is slot 2 on after each call? Can a slot ever be on two chains, or on none?
10. Show `chain-full`. What does `free` hold once the last slot is taken? What should the next push return?
11. In a push, which numbers change, and in what order must you read and write them?
12. What does one call cost now? What does the constructor cost?

## Traps

- **An equal part of the array for each stack.** Ask: "One stack is busy and the rest are idle. What happens to the idle slots?" Let them run `fixed-split-trap`, then show the picture where each stack gets its own part.
- **Counting slots up and never taking one back.** Ask: "A pop has just emptied a slot. Who will use it?" Let them run `no-reuse-trap`, then show the picture where a popped slot is never used again.
- **Writing a slot's next before reading the old one.** Ask: "After this line, how do you find the second free slot?" Let them run `example-1`.
- **Popping an empty stack.** Ask: "What does top hold when the stack has nothing?" Let them run `one-slot-empty`.
- **Pushing when no slot is free.** Ask: "What does free hold after the last slot is taken?" Let them run `example-2`.

## Prerequisites

- A stack: the last value pushed is the first one popped.
- Arrays whose numbers are positions in another array.
- Keeping state in a class across several calls.
