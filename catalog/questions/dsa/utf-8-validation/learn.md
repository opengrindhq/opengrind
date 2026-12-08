## Pattern

A small state machine over a stream of bytes: the state is how many bytes the current character still needs.

## Key insight

The leading bits of a byte say its role. A leader starts a character and sets how many bytes follow, and each following byte must start with `10` and lowers that count. One number is enough to track the whole list.

## Questions that lead there

1. How many bits does a byte have, and which of them tell you its role?
2. What are the allowed leading patterns, and what does each one promise about the bytes after it?
3. A byte starting with `10` appears where a character should begin. Is that allowed?
4. What is the state after the last byte, and what does a non-zero state mean?
5. Which values could a leader take that are not a character start at all?

## Traps

- **Accepting five or more leading ones.** Ask: "What does the statement say about a byte that starts with 11111?" Let them run `five-byte-leader`.
- **Ending inside a character.** Ask whether a list that stops mid-character is valid. Let them run `truncated-tail`.

## Prerequisites

- Bit shifts and masks on small integers.
- Walking an array once while keeping one piece of state.
