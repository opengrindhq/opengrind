## Pattern

A set of what is true now, updated once per event, in order.

## Key insight

The answer asks which positions hold a marble, not how many. A move empties its source and fills its target, and no other position changes.

## Questions that lead there

1. Show `question`. After the first move, which positions hold a marble? Is 7 one of them?
2. How would you follow the moves with no cleverness at all? Show `every-marble`, then step through it.
3. How many marbles does each move read, and how many does it change?
4. How many reads is that for 100,000 marbles and 100,000 moves?
5. Look at what we have to return. Does it matter how many marbles share a position?
6. So what is the least we need to remember between two moves?
7. When a move is made, which positions can go from occupied to empty? Which can go the other way?
8. Show `two-changes`, then step through it. Before each step, ask which position turns red and which turns blue.
9. At the move from 1 to 1, what happens if we add first and remove second?
10. Why do we still sort at the end?

## Traps

- **Forgetting that a pile can move again.** Keeping the starting positions nobody leaves, and adding every target, looks right. Ask: "Is every target still occupied at the end?" Let them run `trap-chain`.
- **Adding the target before removing the source.** It works until a move ends where it starts. Ask what is left on 7 after a move from 7 to 7. Let them run `stay-put`.
- **Moving one marble instead of the pile.** Changing only the first marble found leaves the others behind. Ask how many marbles leave the source. Let them run `example-1`.
- **Returning the set as it is.** A hash set has no useful order. Ask what order the answer must be in. Let them run `example-1`.

## Prerequisites

- Sets: adding, removing and looking up a value in about constant time.
- Sorting a list, and that it costs O(n log n).
