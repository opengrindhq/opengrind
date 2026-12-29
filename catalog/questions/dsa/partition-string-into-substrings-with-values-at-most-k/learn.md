## Pattern

Greedy, from left to right: let each piece take digits while its number stays at most `k`, then start the next piece.

## Key insight

Slide any cut to the right until one more digit would pass `k`. The piece before it is still allowed. The piece after it only loses front digits, so its number gets smaller. Waiting to cut never adds a piece.

## Questions that lead there

1. Show `question`. What makes a piece not allowed?
2. How would you find the fewest pieces with no cleverness at all? How many plans is that for twenty digits?
3. Show `slide` with the plan that cuts early. The first cut moves one digit right. What happens to the number before it, and to the number after it? Then show the first cut moved.
4. When must that cut stop moving?
5. Show the second cut moved. Where did the fourth piece go?
6. Could moving a cut to the right ever add a piece? So which plan is the only one to build?
7. A piece is worth `value` and you add the digit `d`. What is it worth now?
8. If one more digit takes the piece over `k`, could two more digits bring it back? Show `walk`, then step through it.
9. What if a piece can't take even its first digit? Show `blocked`, one part at a time.

## Traps

- **Refusing a piece equal to the limit.** Ask what "at most" says about a piece worth exactly the limit. Let them run `two-digits-equal-k`.
- **Checking only the first digit against the limit.** Ask where else a digit that is too big could be. Let them run `late-big-digit`.
- **Counting cuts instead of pieces.** Ask how many pieces a string has with no cut at all. Let them run `one-digit-fits`.
- **Making every piece as wide as the limit.** Ask whether two pieces with the same number of digits always both fit. Let them run `mixed-typical`.
- **A 32-bit number for the piece.** Ask how big the number can be just before it is refused. Let them run `random-digits`.

## Prerequisites

- Building a number from its digits, one at a time.
- Walking a string once with a position that moves forward.
