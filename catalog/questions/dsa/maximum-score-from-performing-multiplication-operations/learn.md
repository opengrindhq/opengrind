## Pattern

Choose from both ends, and keep the best score for each state the choices can lead to. This is dynamic programming over the turn and the number of front takes.

## Key insight

After some turns, the values left form one block, fixed by how many were taken from the front. Routes that reach the same block can add the same from there on, so only the best score among them matters.

## Questions that lead there

1. Show `question`. What can you take on the first turn, and what can you take after that?
2. Would you take the better product each turn? Show `better-now`, then step through it. Where should the 5 have gone?
3. If you can't judge a take by its product alone, what else do you need to know?
4. Show `every-order` and step through it. At each box, what is scored now and what comes later? Which two boxes ask the same question?
5. How many orders of ends are there for 300 turns?
6. The two orange boxes were reached in different orders. Why do they hold the same values?
7. After t turns, which one number tells you what is left?
8. Two routes reach the same block with scores 7 and 1. Can the 1 ever win?
9. Show `front-counts` and step through it. Which two boxes does each score lead to? When two ways lead to the same box, what is kept, and why is that safe?
10. After two turns the line holds 9, 7 and 8. Why can't we keep only the 9?

## Traps

- **Taking the bigger end.** With a negative multiplier, the smaller value scores more. Let them run `sign-trap`.
- **Taking the better product now.** The big value may be worth more on a later turn. Let them run `greedy-product-trap`.
- **Starting a new line at 0.** A 0 that no route scored beats a real negative score. Let them run `one-value-each`.
- **Keeping only the leader after each turn.** A lower score with a different block can still win. Let them run `example-4`.
- **Trying every order of ends.** It is right, but far too slow for 300 turns. Let them run `large-random-max`.

## Prerequisites

- Recursion with two choices at each step.
- Filling a grid one line at a time from the line before.
- Indexing a list from its end.
