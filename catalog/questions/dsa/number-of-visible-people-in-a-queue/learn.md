## Pattern

Walk the line from one end and keep the people you have passed in a stack that stays sorted by height.

## Key insight

A new person sees the people they can reach over, and those people are exactly the shorter ones on top of the stack, plus the first taller person beneath them. Once a shorter person is passed, nobody further left can see them, so each person needs to be popped only once.

## Questions that lead there

1. Take `4, 2, 3, 1`. Which people can the person with height 4 see, and what blocks the view to the last one?
2. For the person with height 2, who is the first taller person on their right?
3. If you know what the person with height 3 can see, how much of that do you need to rescan for the person with height 4?
4. When a new person arrives, which people already passed stop being visible to anyone further left?
5. What do you store about the passed people so you can decide that in one step each?

## Traps

- **Counting only the people popped off.** Ask whether the taller person left on top is visible. Let them run `blocked-by-taller`.
- **Counting yourself.** Ask what happens if the new person is on the stack when they look. Let them run `single-person`.

## Prerequisites

- Stacks: push, pop and reading the top.
- Walking an array from either end.
- Why one scan through a sorted stack can replace rescanning.
