## Pattern

Two pointers moving in the same direction: one reads the string, the other reads the sorted positions.

## Key insight

The positions count characters in `s`, so leave `s` unchanged and write a new result. The positions are sorted, so only the next unused one needs comparing with the character being read.

## Questions that lead there

1. Show `question`. What does each number in `spaces` count: characters of `s`, or characters of the string being returned?
2. Suppose you insert each space at its position as given. Show `wrong-place`, then step through it. Why does the second space land before the wrong character?
3. How far has a character moved once some spaces are in before it?
4. Show `insert`, then step through it. How many boxes does each new space make us write?
5. With 300,000 characters and 300,000 positions, about how many boxes is that?
6. The trouble starts when the string changes under the positions. What could we leave unchanged?
7. If we read `s` from the left, which position do we need to look at first? When do we need the one after it?
8. Show `one-pass`, then step through it. When the position at `p` is not `i`, why is it safe to write no space?
9. What happens for position 0, and what happens when no position is left? Show `edges`, then step through it.

## Traps

- **Forgetting that earlier spaces move the characters.** Ask: "After one space is in, which character is in box 3?" Let them run `naive-trap`.
- **Dropping position 0.** Ask: "What does position 0 ask for?" Let them run `zero-trap`.
- **Stopping when the positions run out.** Ask: "Which characters are still not written?" Let them run `example-2`.
- **Moving to the next position when no space was written.** Ask: "Has that position been used yet?" Let them run `sparse-long`.

## Prerequisites

- Reading a string one character at a time.
- Building a string by adding to a list, then joining it.
