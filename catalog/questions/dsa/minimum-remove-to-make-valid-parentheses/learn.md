## Pattern

Match brackets by counting from one side, then fix what the matching leaves over.

## Key insight

A closing bracket with no open bracket before it can never be matched, so it must go. After that pass, the opening brackets still waiting for a closing bracket must go too. Removing the rightmost of them keeps every opening bracket that is kept matched.

## Questions that lead there

1. Walk from the left. Which closing bracket has nothing waiting for it?
2. What happens to an opening bracket that never gets closed?
3. How can you tell, at the end of the walk, how many opening brackets are left over?
4. If that many must go, which opening brackets are safe to remove?

## Traps

- **Dropping only the extra closing brackets.** Ask what happens to an opening bracket that nothing closes. Let them run `trap-open-left`.
- **Removing the first opening brackets.** Ask what the rest of the string looks like after the early ones go. Let them run `trap-first-open`.
- **Expecting one answer.** Ask whether `(a()` has more than one correct result. Let them run `many-answers-open`.

## Prerequisites

- Counting open and closing brackets as you read a string.
- Reading a string from both ends.
