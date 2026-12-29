## Pattern

Dynamic programming sped up with a monotonic deque. Each answer needs the smallest earlier answer in a moving block of starts, and the deque keeps that one at the front.

## Key insight

Fix the piece's last character. Its allowed starts are one block: not too far back for the frame, and not after the start of the last equal pair. Both ends of the block only move right. A start is useless once a later one needs no more pieces, because the later one also stays in reach longer. Drop it, and the front is always the best start.

## Questions that lead there

1. Show `question`. What makes the left piece allowed and the right one not?
2. Suppose you close each piece as soon as it is allowed. What happens? Show `too-early`, then step through it.
3. Now make the first piece as long as the frame lets you. What is left over?
4. Fix the last character of a piece instead. If you knew the fewest pieces before each start, how would you get the fewest here?
5. Which starts are too far back? Which are too late?
6. Show `starts`, then step through it. What shape do the blue and green cells make in each row, and which way does that shape move?
7. How many starts does this try for 100,000 characters when the frame is just as large?
8. Two starts are allowed, and the later one needs no more pieces. Will the earlier one ever be chosen again?
9. If you always drop those, in what order are the ones left? Which one do you read?
10. Show `front`, then step through it. Why does start 2 wait, instead of being dropped?
11. How many times can one start join and leave?

## Traps

- **Closing a piece at its first equal pair.** Ask: "Must a piece stop as soon as it is allowed?" Let them run `cut-early-trap`.
- **Always taking the longest piece.** Ask: "What is left for the next piece?" Let them run `example-1`.
- **Letting in starts with no equal pair after them.** Ask: "Which two neighbours are equal in that piece?" Let them run `pair-alternating`.
- **Never letting the front go.** Ask: "How long is the piece from the front to here?" Let them run `all-equal-split`.
- **Returning infinity.** Ask: "What does the caller expect when there is no cut?" Let them run `one-char`.

## Prerequisites

- Dynamic programming over the first characters of a string.
- A deque, a list that adds and removes at both ends.
