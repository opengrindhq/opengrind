## Pattern

Backtracking where only the first choice is free. Each first piece starts a chain, and the rest of the chain is forced.

## Key insight

The first piece's value fixes every later value, and each value fixes its own digits and length. So try each length for the first piece and follow its chain. There are at most `n - 1` chains to follow.

## Questions that lead there

1. Show `question`. How would you cut these digits, and what are the values?
2. How many gaps are there between the digits of a string, and how many ways to cut them? What does one more digit do to that number?
3. Now take 7778. If the first piece is 7, what must the next piece be worth? Can any later cut save this start?
4. Show `every-cut`, then step through it. How many checks did it take to rule out all seven rows?
5. So once the first piece is chosen, what is left to choose?
6. Say the next piece must be worth 9, and the digits left are 0908. Where does the piece end, and why nowhere else?
7. What if the next piece must be worth 0? What can come after it?
8. Show `forced-chain`, then step through it. Why did the first piece 1 fail, and who decided the cuts after 11?
9. What would go wrong on 3002 if we looked for the next value right after the cut? Show `zeros-trap`.
10. How much work is one chain, and how many chains are there?

## Traps

- **Not skipping leading zeros.** Ask what 002 is worth. Let them run `trap-leading-zeros`.
- **Treating 0 like any other value.** Skipping the zeros of a 0 piece leaves nothing to match, so 1000 is rejected. Let them run `example-2`.
- **Letting a 0 piece stop early.** Ask what could follow a piece worth 0. Code that returns true at the first zero, with other digits left, fails `big-zero-heavy`.
- **Returning true after one match.** Digits may be left over. In 214, the 2 and 1 match but the 4 does not. Let them run `big-zero-heavy`.
- **Giving every piece the same length.** From 10 to 9 the length drops. Let them run `descending-long`.
- **Counting the whole string as one piece.** The question asks for two or more. Let them run `one-digit`.
- **Values in a 32-bit integer.** A first piece can have ten digits, such as 9999999999. In C++ or Java, let them run `near-overflow`.

## Prerequisites

- Reading a stretch of a string as a number.
- Loops with a position that moves along a string.
- Counting the ways to cut a string: each gap is cut or not.
