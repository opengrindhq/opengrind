## Pattern

Set lookup: collect what one side has, then ask about each item of the other side.

## Key insight

For a piece of the reversed string, only one thing matters: is it anywhere in the string? A set of the string's pieces answers that in one lookup, in place of a comparison with every piece.

## Questions that lead there

1. Show `question`. Which two-letter pieces does the top row have? Which does the bottom row have?
2. Does a shared piece have to sit at the same place in both rows?
3. How would you check with no cleverness at all? Show `every-pair`, then step through it.
4. When nothing matches, how many cells of the grid get checked? How does that grow with the string's length?
5. Take one piece of the reversed string. What is the only thing you need to know about it?
6. What could you store about the string, so that this question takes one step?
7. Show `lookup`, then step through it. What must be finished before the first lookup, and why?
8. When a lookup finds nothing, how much of the grid is settled?
9. What does reading backwards do to one piece? What does that say about a double letter?

## Traps

- **Matching the letters in either order.** Ask: "Is xy in the reversed string, or only yx?" Let them run `ascending-run`.
- **Asking for a palindrome.** Ask whether the whole string has to match, or just one piece. Let them run `pair-at-far-ends`.
- **Comparing only pieces at the same place.** Let them run `example-4`, where the shared piece starts at position 1 in one string and 2 in the other.
- **Reading one piece too many.** A slice from the last letter is one letter long, so a single letter matches itself. Let them run `one-letter`.
- **Turning the reversed string's pieces back round before the lookup.** That compares the string with itself. Let them run `example-2`.

## Prerequisites

- Reading a part of a string by its start and end positions.
- Reversing a string.
- A set: adding an item, and asking whether an item is in it.
