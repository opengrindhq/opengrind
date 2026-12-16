## Pattern

Two pointers from opposite ends, where each step safely throws one candidate away.

## Key insight

A tank that uses the shorter of the two end walls can never beat the one just measured: any partner closer in makes it narrower, and its height is still capped by that same short wall. So that wall is finished, and you can step past it.

## Questions that lead there

1. Show `any-pair`. Write the brute force out loud. How many pairs is that for 100,000 walls?
2. Show the first step of `walk`. Which single tank is the widest? Measure it.
3. In that tank, which wall decides the height?
4. Pair that wall with any wall closer in. Can the tank get wider? Can it get taller?
5. So what can you say about every tank that uses that wall?
6. Step `walk` to its crosses. What does that let you do with the short wall, and what happens to the bracket?

## Traps

- **Moving the taller wall.** Ask: "The short wall is still there. What limits the next tank?" Let them run `move-taller-trap`.
- **Picking the two tallest walls.** Ask whether a taller tank is always a bigger one. Let them run `tallest-pair-trap`.
- **Assuming the widest tank wins.** Let them run `outermost-trap`.
- **Equal heights.** When the two ends are equal, either can be dropped. Ask why.

## Prerequisites

- Arrays and a single pass over them.
- Saying why a greedy step is safe (an exchange argument), at least informally.
