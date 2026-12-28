## Pattern

Sort two lists and walk them together with two pointers, then step back from the point where the walk ended.

## Key insight

Only the last person to get on the last bus matters. After them there is no seat. Just before anyone who got on, you would have their seat.

## Questions that lead there

1. Show `question`. If you arrive at some minute, what decides whether you get a seat?
2. How could you test one minute for sure? Which minute would you test first?
3. Show `each-minute`, then step through it. Which minutes fail because they are used, and which because there is no seat?
4. Times go up to a billion. What does testing every minute cost?
5. Look at the free minutes that failed. Which passenger do they all come after?
6. How can you find that passenger by filling the buses only once? Show `fill`, then step through it.
7. Suppose you arrive just before someone who got on. Whose seat do you get?
8. That minute may be used. What then, and why is it safe to go back again? Show `step-back`, then step through it.
9. What changes when the last bus leaves with a seat empty? Show `seat-left`, then step through it.

## Traps

- **Trusting the last bus to have a seat.** Ask who has already taken the seats when you arrive. Let them run `last-bus-full`.
- **Stepping back only once.** The minute before may be used as well. Let them run `example-3`.
- **Going back from the last passenger to arrive, not the last to get on.** Ask whether that passenger got a seat. Let them run `example-4`.
- **Forgetting to step back when a seat is left.** The minute the bus leaves can be used by a passenger too. Let them run `riders-at-departure-time`.
- **Walking the buses in the order given.** The bus that comes last in the list may not leave last. Let them run `shuffled-buses`.

## Prerequisites

- Sorting a list and walking it once.
- Checking whether a value is in a set.
