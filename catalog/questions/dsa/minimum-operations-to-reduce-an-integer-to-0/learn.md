## Pattern

A greedy choice on the lowest binary digits: fix the last digit, halve, and repeat.

## Key insight

Halving an even number is free, because all its moves halve with it. An odd number must move by 1, and the neighbour that is a multiple of 4 is never the worse side.

## Questions that lead there

1. Show `question`. Which numbers can you clear in a single move?
2. What would you try first on 7? Show `largest-first`, then step through it. How many moves does each 1 digit cost?
3. Can you clear 7 in two moves?
4. Take an even number, such as 28. Would a move of 1 ever help? What could two such moves be replaced by?
5. Show `halving`. If every move is even, what happens to the count when you halve everything?
6. Now take 29. Can it reach 0 without any move of 1? How many of them does it need?
7. After 29 steps down or up, what are the two halves? What do you notice about them?
8. Show `never-worse`. Where can 15 go, and how fast does 14 get to the same places?
9. So which neighbour of an odd number should you pick, and how do you recognise it?
10. Show `walk`, then step through it. Which steps are counted?

## Traps

- **Taking the largest power first.** Ask: "Is there a way that goes up before it goes down?" Let them run `seven`.
- **Always stepping down from an odd number.** Ask what happens to a long run of 1 digits. Let them run `fifteen`.
- **Counting the halvings.** Ask: "Is halving a move the question allows?" Let them run `two`.
- **Swapping the two directions.** Ask where 1 goes, and where it goes after that. Let them run `one`: the loop never ends.

## Prerequisites

- Reading a small number in binary.
- Division and remainders.
- Saying why a greedy choice is safe.
