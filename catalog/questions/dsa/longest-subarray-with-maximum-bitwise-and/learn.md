## Pattern

Reasoning about the best possible value first, then about which pieces can reach it.

## Key insight

Adding a number to a bitwise AND can only clear bits, so the AND never grows past the smallest number it holds. The best AND is therefore the largest number itself. A piece reaches it only if every number in the piece equals that largest value, so the answer is a run of equal values.

## Questions that lead there

1. What is the AND of a piece holding a single number?
2. If you add a number to a piece, can its AND go up?
3. So what is the biggest AND any piece could ever have?
4. Which numbers would a piece need to reach that value?
5. Once you know which numbers count, what are you counting: all of them, or only the neighbours in a row?

## Traps

- **Counting every copy of the largest value.** Copies apart from each other don't form one piece. Let them run `spread-maximum`.
- **Forgetting the run at the end.** A scan that only records a run when something smaller ends it misses a run at the end of the list. Let them run `trailing-run`.
- **Trying every piece.** It is correct, but it checks about five billion pieces at 100,000 numbers. Ask how many pieces there are, and let them time it on `max-planted-run`.

## Prerequisites

- Bitwise AND: each bit of the result is set only when every number has that bit set.
- Scanning a list once while keeping a running count.
- Contiguous pieces of a list, and how many there are.
