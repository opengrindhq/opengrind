## Pattern

One pass that counts every character, then a filter that keeps the characters counted more than once.

## Key insight

A count for each character can be built in one pass, so no character needs its own scan. Keep the characters in the order they first appear, because the answer must come out in that order.

## Questions that lead there

1. In the brute force, how many times does the scan run for each new character?
2. Could you record each count as you read, instead of looking ahead?
3. After one pass, what is left to pick out?
4. In what order should those characters be listed?

## Traps

- **Keeping the singles.** Ask: "Should a letter that appears once be in the answer?" Let them run `alphabet-run`.
- **Sorting the answer.** Ask: "What order does the task ask for?" Let them run `first-seen-order`.
- **Only neighbours.** Ask: "Must the two copies of a letter sit side by side?" Let them run `mississippi-typical`.

## Prerequisites

- Iterating over a string one character at a time.
- Dictionaries or maps from keys to counts.
