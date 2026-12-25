## Pattern

One greedy pass from left to right that counts the brackets with no partner. A short sum then turns that count into swaps.

## Key insight

A closing bracket is a problem only when no opening bracket waits before it. Swapping the first such bracket with the last lonely opening one fixes two of them. No swap can fix more, so the answer is half the count, rounded up.

## Questions that lead there

1. Show `question`. Which bracket is the first with nothing to pair with?
2. How would you find the fewest swaps with no cleverness at all? Show `search`, then step through it.
3. Two of those strings are balanced. Why does the search take the nearer one first?
4. How fast does the number of arrangements grow with the length?
5. Now read the string only once. When you reach a closing bracket, what do you need to know about the brackets before it?
6. What if nothing is waiting? Show `scan`, then step through it.
7. The scan leaves some closing brackets with no partner. How many opening brackets have none, and where do they stand?
8. Show `swaps` with only the lonely brackets. Which two would you swap first, and how many does that fix?
9. Show the first swap. Can any single swap fix three? Count the extra closing brackets up to the last red one.
10. One lonely closing bracket is left. What does it cost? Show the second swap.

## Traps

- **One swap for each lonely closing bracket.** Ask: "How many closing brackets does one swap fix?" Let them run `two-closers`.
- **Rounding the half down.** Ask: "With one lonely closing bracket, are zero swaps enough?" Let them run `flip-pair`.
- **Letting depth go below zero.** Ask what a depth of minus one does to the next pair. Let them run `alternate-six`.

## Prerequisites

- Strings and a single pass over them.
- What makes a string of brackets balanced.
