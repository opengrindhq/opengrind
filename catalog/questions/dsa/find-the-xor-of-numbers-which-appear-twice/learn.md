## Pattern

One pass with a hash set of the numbers already read, acting only when a number is met again.

## Key insight

The second copy of a number is the one moment we know it is a pair. Act only then, and each pair goes into the answer exactly once, while a number that appears once never does.

## Questions that lead there

1. Show `question`. Which numbers here belong in the answer, and which one doesn't?
2. What is `7 ^ 6`, bit by bit? And what is `7 ^ 7`?
3. You are at the first 7. How could you find out whether it has a twin, with no cleverness at all? Show `every-pair`, then step through it.
4. Why does each number look only at the numbers after it? What would happen if both 7s found each other?
5. That search reads the same numbers many times. When you reach the second 7, what have you already read?
6. What would you need to remember to know, at once, that this 7 is a second copy?
7. What should happen on a first copy, and what on a second? Show `second-copy`, then step through it.
8. What is returned when no number is ever met again?

## Traps

- **XORing every number in the list.** The two copies cancel, so only the single numbers are left. Ask what `6 ^ 6` is, then let them run `pairs-only`.
- **XORing each different number once.** The single numbers get in too. Let them run `trap-singles-mix`, and ask which numbers should have stayed out.
- **Searching the whole list for a twin.** Both copies find each other, so the pair goes in two times and cancels. Let them run `pairs-only`.
- **Adding the numbers up.** A sum equals the XOR only when no two of the numbers have a 1 in the same place. Let them run `example-4`: 7 + 6 is 13, but 7 ^ 6 is 1.

## Prerequisites

- Arrays and a single pass over them.
- Binary digits, and what XOR does to two bits.
- A set, and asking whether it holds a value.
