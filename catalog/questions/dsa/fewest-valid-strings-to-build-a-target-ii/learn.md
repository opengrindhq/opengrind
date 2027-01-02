## Pattern

Dynamic programming from left to right over the target. A binary search finds how far one piece can go from each start, and a heap of waiting pieces gives the cheapest one that still reaches.

## Key insight

Cutting a valid piece short leaves a valid piece. So each start is described by one number, its longest piece, and every end up to there is within reach.

## Questions that lead there

1. Show `question`. Which strings can you use as pieces here?
2. What would you take first, and why? Show `longest-first`, then step through it.
3. So which ends must you consider from a start? What would you store for each position?
4. Show `every-piece`, then step through it. Why is a start's count final by the time you use it?
5. What does this cost when the target and a word are all the same letter?
6. You try one piece and it is valid. What do you know about the shorter ones? And if it isn't valid, what about the longer ones?
7. How would you pick the next length to try? Show `find-reach`, then step through it.
8. How can one test be quick when the piece is thousands of letters long?
9. Now you know the longest piece from every start. For one end, which of those pieces can finish there?
10. Which of them do you want, and when can one be thrown away? Show `sweep`, then step through it.

## Traps

- **Always taking the longest piece.** Ask what the leftover letters begin with. Let them run `greedy-trap`.
- **Using only whole words.** Any beginning of a word counts. Let them run `shorter-piece-needed`.
- **Keeping a piece that has ended.** Ask whether the front piece still gets to this position. Let them run `example-2`.

## Prerequisites

- Dynamic programming over one list of positions.
- Binary search on a yes-or-no question.
- A hash set, and what a hash of a string is.
- A heap that gives its smallest item.
