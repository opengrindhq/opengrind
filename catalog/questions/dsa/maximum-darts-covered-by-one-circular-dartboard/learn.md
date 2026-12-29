## Pattern

The board can go anywhere, so there are endlessly many places to try. Show that some best place touches the input, then try only those places.

## Key insight

A board that covers two or more darts can be moved until two of them are on its edge, and it loses none on the way. So only the boards with a pair of darts on the edge need counting, and each pair has at most two.

## Questions that lead there

1. Show `question`. If I tell you where the centre is, how do you count the darts?
2. Which places would you try for the centre? Is a dart a good place? Show `centre-on-dart`, then step through it.
3. Where is the board that covers three, and why did we miss it?
4. Show the first stage of `slide`. This board covers three darts. If I push it a little, when does it lose one?
5. So how far can we push it safely? Show the second stage.
6. With A on the edge, how can the board still move? Show the third stage. What do we now know about some best board?
7. Two darts are on the edge. What does that say about the centre? Show `two-centres`, one stage at a time.
8. When does a pair have no board at all? When does it have only one?
9. Now put it together. Show `close-pairs`, and ask for each pair's two counts before you step.
10. What is the answer if every pair is too far apart?
11. How many boards do we count for 100 darts, and how much work is each one?

## Traps

- **Centring the board on a dart.** Ask where a board would go to cover two darts that are ten apart with radius five. Let them run `midpoint-pair`.
- **Trying only the spot halfway between two darts.** The best board may have to lean to one side to reach a third. Let them run `clustered-box`, where this finds one dart too few.
- **Leaving out darts on the edge.** The two darts of the pair are always there. Let them run `twelve-on-edge`.
- **No allowance for rounding.** A dart on the edge can measure a hair outside. The tests don't catch this, so give them two darts at (33, 21) and (33, 22) with radius 3. The plain comparison answers 1, not 2.
- **Forgetting to skip a pair that is too far apart.** The square root gets a negative number. In Python, let them run `far-pair`, which stops with an error. In the other languages the root is not a number, both boards count 0, and the answer still comes out right. There, ask what the centre would be.
- **Starting the best at 0.** When no pair is close enough, no board is ever counted. Let them run `lone-dart`.

## Prerequisites

- The distance between two points, and why squared distances can be compared instead.
- The sides of a right triangle.
- Why code should not expect two rounded decimals to be exactly equal.
