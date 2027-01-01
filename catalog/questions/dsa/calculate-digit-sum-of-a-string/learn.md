## Pattern

Simulation: a loop that plays one round at a time, and steps through the string `k` places at a time inside it.

## Key insight

Every round is the same work on a new string, so one loop holds them all. Inside a round, the chunks start at 0, `k`, `2k` and so on, so each can be read where it stands.

## Questions that lead there

1. Show `question`. Where are the first three cuts, and how long is the last chunk?
2. How would you play one round on paper? Show `cut-front`, then step through the first round.
3. Look at the purple boxes. What happens to those characters at every cut?
4. The first round gave 15, 11 and 3. What string does the next round start with, and what is its first chunk?
5. When do we stop? Show `rounds`, then step through it.
6. One round there left the length the same. How can that happen, and why can't it go on forever?
7. Back inside one round: at which positions do the chunks start? Do we need to cut anything off?
8. Show `walk`, then step through it. What does `start` do after each chunk?
9. How does your loop handle the last chunk when fewer than `k` characters are left?

## Traps

- **Skipping the short last chunk.** Ask: "Which characters did your loop never read?" Let them run `short-tail-dropped`.
- **Keeping only the last digit of a sum.** Ask what 9 + 9 looks like in the new string. Let them run `two-digit-sums`.
- **Playing only one round.** Ask whether the new string is short enough yet. Let them run `carry-in-second-round`.
- **Playing a round when the length equals k.** The rule says longer, not as long. Let them run `length-equals-k`.
- **Turning the string into a number.** Zeros at the front vanish. Let them run `zeros-only`.

## Prerequisites

- Taking part of a string by position.
- Turning a digit character into a number, and a number back into text.
