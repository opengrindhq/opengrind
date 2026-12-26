## Pattern

A two-player game settled from its smallest position up, where each answer is read from smaller ones. This is dynamic programming over pile sizes.

## Key insight

A pile wins exactly when some move leaves the other player a losing pile. One such move is enough, and a pile loses only when every move fails.

## Questions that lead there

1. Show `question`. Which pile has already lost for the player to move, and why?
2. From 1 stone, what can you take, and what does the other player face?
3. From 2 stones, what are your moves? Who wins?
4. In general, what must a move leave behind for you to win?
5. So which sizes must be settled before size `i`? Show `every-number`, then step through it.
6. How many tests is that for 100,000 stones? Which of them were never moves at all?
7. Once one square leaves a losing pile, can a bigger square change the answer? Show `first-stop`, then step through it.
8. Why do sizes 5 and 7 get no early stop?
9. Would always taking the biggest square win? Ask for a guess on 8 stones, then show `biggest-take` and step through it.
10. How many squares can fit in a pile of `i`, and what does that make the total cost?

## Traps

- **Taking the biggest square each time.** Ask: "What does that move leave for the other player?" Let them run `trap-largest-square`.
- **Taking only one stone at a time.** Then odd piles would always win. Ask what else may be taken from 5. Let them run `trap-single-stones`.
- **Marking the empty pile as a win.** The player to move there has no move and loses. Every other size is built on it. Let them run `typical-ten`.
- **Needing every move to win.** One move that leaves a losing pile is enough, since the player chooses. Let them run `typical-hundred`.
- **Trying squares bigger than the pile.** In Python a negative index reads from the end of the list and gives no error. Let them run `typical-thirty-four`.

## Prerequisites

- Lists and nested loops.
- Perfect squares, and roughly how many there are up to a number.
- Reusing an answer already worked out for a smaller input.
