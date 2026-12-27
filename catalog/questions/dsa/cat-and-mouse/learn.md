## Pattern

Retrograde analysis: settle the positions of a game backwards from the finished ones, with a breadth-first search and a count of open moves.

## Key insight

One good move settles a position as a win at once. A position is lost only when every one of its moves is known to lose, so count the open moves down to zero.

## Questions that lead there

1. Show `question`. The Mouse is to move. What happens if it steps onto the Cat? What if it steps to node 3?
2. What do you need to know to say who wins from here? Do you need to know how they got here?
3. So a position is three things. How many positions are there with 50 nodes?
4. Which positions are over before anyone moves, and who has won each?
5. Show `two-rules` with only the two positions. One move goes into the hole. What can you say about the first position, without looking at its other move?
6. In the second one, one move is caught. Is the position lost now? What are you waiting for?
7. How could you tell, cheaply, that the last open move has just gone bad?
8. Show `backwards` up to its first step. Which cells can you settle from the ones already filled in? Then step through it.
9. The start was the last cell to settle. Why did it have to wait?
10. Take the third example. The queue is empty and the start still holds 0. What does that mean for the two players?
11. Show `no-hole-for-the-cat`. How many moves does the Cat really have?

## Traps

- **Counting the hole as one of the Cat's moves.** The count never reaches zero, so a won game is called a draw. Let them run `square-trap`.
- **Calling a position lost after its first bad move.** Ask: "Has the Mouse another move?" Let them run `six-cycle-far`, where this gives the win to the Cat.
- **Leaving the Mouse's move onto the Cat out of its count.** It is legal, and it is a losing move that must be counted off. Let them run `example-2`.
- **Playing forward and saving every result.** A draw found because one line repeated gets saved, and is wrong when the position is reached another way. Let them run `long-chain`.
- **Starting from a shared node only with the Cat to move.** It is a Cat win whoever moves next, and the Cat's own catches are found from the ones where the Mouse moves next. Let them run `star-hub`.

## Prerequisites

- Breadth-first search with a queue.
- A graph as lists of neighbors.
- Describing a game by its positions.
