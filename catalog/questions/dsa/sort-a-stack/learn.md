## Pattern

Recursion on a stack: set the top value aside, solve the rest, then put the value back where it belongs.

## Key insight

If the rest of the stack is already sorted, one value only has to move down past the values that are smaller than it. Once it is placed, the sorted order holds. The recursion handles everything else.

## Questions that lead there

1. If the stack were empty, what would sorting it involve?
2. Suppose everything except the top value is sorted. How would you add the top value back in?
3. In a descending stack, which value sits on top? What does that tell you about the values you must move past?
4. When the top value is smaller than the one you are placing, where can it go?
5. What does the recursion look like if you keep moving values off until the new value fits?

## Traps

- **Sorting ascending.** Ask which value should sit at the bottom when the stack is done. Let them run `two-items`.
- **Moving only one value.** Ask what happens when the value belongs two levels down. Let them run `deep-insert-trap`.
- **Forgetting to put the moved values back.** Ask where the values you popped go. Let them run `deep-insert-trap`.

## Prerequisites

- Recursion with a base case.
- Push, pop and top on a stack.
