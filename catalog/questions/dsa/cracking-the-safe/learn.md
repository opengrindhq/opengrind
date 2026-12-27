## Pattern

A walk on a graph where every edge must be used exactly once (an Eulerian circuit). Each code is an edge between two blocks of digits. A stack lets us write the answer from its end.

## Key insight

Every block has as many codes leaving it as arriving, so a walk can get stuck only on the block where it began. Write that last digit down, step back, and let any unused code start a detour that fits in right there.

## Questions that lead there

1. Show `question`. How many codes are there, and how many digits does the string have?
2. After the first code, how many new codes can one more digit open? So what is the shortest length we can hope for?
3. The last two digits typed are 01. Which codes can the next digit open? Show `moves` up to the first arrow.
4. After typing 1, what are the last two digits? Show every code. What must a walk do with these arrows?
5. Which digit would you type from each box? Show `stranded`, then step through it.
6. Which code is left over, and which box does its arrow leave from?
7. How many arrows leave each box, and how many arrive? So where is the only place a walk can get stuck?
8. What does that tell you about the digit typed just before getting stuck? Show `from-the-end`, then step through it until the walk is stuck.
9. Box 1 still has an unused arrow. Does its digit go before or after the one already written? Step on to the end.
10. The code adds each finished digit to the end of a list. What must it do before returning?

## Traps

- **Never backing up.** Ask: "The walk has stopped. Which code did you never open?" Let them run `greedy-trap`.
- **Making a box for each whole code.** Ask how many of the digits already typed matter for the next code. Let them run `example-3`.
- **Leaving out the first block's zeros.** Ask what was typed before the first arrow. Let them run `example-2`.
- **Forgetting to reverse.** With codes of two digits the string still works, so the slip hides. Ask which digit was written down first. Let them run `example-3`.

## Prerequisites

- Graphs with directed edges, and a depth-first walk.
- A stack.
- Writing a number in base k.
