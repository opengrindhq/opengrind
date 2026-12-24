## Pattern

A stack of positions. It holds the brackets that have no partner yet, so its top says where the balanced piece ending here is cut off.

## Key insight

No balanced piece can hold a bracket whose partner is missing. So when a pair closes, the longest piece ending there starts just after the last bracket that still has no partner.

## Questions that lead there

1. Show `question`. Which brackets here have a partner, and which don't?
2. Walk along one piece with a count, up for an opening bracket and down for a closing one. What must the count do for the piece to be balanced?
3. How would you find the longest piece with no cleverness? Show `every-start`, then step through it.
4. When the count drops below zero, why can we stop walking from that start?
5. How many steps is that for 15,000 opening brackets and then 15,000 closing ones?
6. Would one walk with two counts do? Show `counts-only`, then step through it. Which bracket spoiled it?
7. What would we have to remember about that bracket, besides that it exists?
8. A pair has just closed. How far back can the balanced piece reach?
9. A closing bracket comes and nothing is open. What does that do to every later piece?
10. What can we put in at the start, so that a piece beginning at position 0 gets the right length?
11. Show `no-partner`, then step through it. At the last step, why is the piece 4 long and not 2?

## Traps

- **Counting matched pairs anywhere.** Ask: "Do the two pairs touch each other?" Let them run `reset-after-extra-close`.
- **One count from the left.** Ask: "What happens to the counts after an opening bracket that never closes?" Let them run `dangling-open-trap`.
- **Nothing on the stack at the start.** Ask: "In `()`, what do you subtract from when the pair closes?" Let them run `single-pair`.
- **Measuring only the pair that just closed.** Ask: "What if another balanced piece ends right before it?" Let them run `example-1`.

## Prerequisites

- A list used as a stack, adding and taking only at the end.
- Checking whether a whole string of brackets is balanced.
- The length of a run, from the position just before it and the position of its last item.
