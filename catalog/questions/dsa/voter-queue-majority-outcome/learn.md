## Pattern

Two passes in opposite directions, each remembering the last supporter it met, then a comparison at each position.

## Key insight

Everyone moves at the same speed, so the nearest supporter on a side always arrives first. Its distance is its arrival time. Each neutral voter needs only two numbers: the distance to the nearest B on its left, and to the nearest A on its right.

## Questions that lead there

1. Show `question`. Which way does each letter walk? Which supporters could ever reach the voter at position 0?
2. How would you find the winner by just playing it out? Show `seconds`, then step through it.
3. In that picture, what happened to the voter at position 4, and why did it never change later?
4. With 100,000 voters, how many seconds might you have to play, and how much moves each second?
5. Now stand at one voter. Two B supporters are on its left. Which one matters, and when does it arrive?
6. So what must a walk from the left remember, and what happens when it meets another B? Show `left-walk`, then step through it.
7. What should the number be when no B has come yet?
8. Which way must the walk for A go? Show `right-walk`, then step through it.
9. With both numbers at a voter, how do you decide it? Show `decide`, then step through it.
10. What if both numbers say that nobody comes? Show `out-of-reach`, then step through it.

## Traps

- **Giving a tie to one side.** Ask: "What if both land in the same second?" Let them run `tie-goes-to-a-trap`.
- **Measuring from the first supporter of the walk.** Ask which of two B supporters on the left arrives sooner. Let them run `example-4`.
- **Looking for the nearest letter on either side.** An A on the left walks away and never arrives. Let them run `scattered`.
- **Starting the remembered position at 0.** That invents a supporter at the left end. Let them run `far-apart`.
- **Deciding only voters with a supporter on both sides.** One supporter is enough to win a voter. Let them run `example-1`.

## Prerequisites

- Strings, and reading them by index.
- Loops that run forwards and backwards.
- The distance between two positions as a difference.
