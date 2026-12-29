## Pattern

Interval scheduling on intervals we first have to find: each letter gives at most one, and we take them by where they end.

## Key insight

A special piece starts at some letter's first copy, and must stretch until every letter inside has all its copies inside. That gives at most 26 pieces. Taking the one that ends first always leaves the most room for the rest.

## Questions that lead there

1. Show `question`. Pick the letter x. Which positions must a special piece with an x in it cover?
2. How many pieces would we check with no cleverness at all, for 50,000 letters?
3. Can a special piece start at a letter's second copy? So how many starts are there to try?
4. Show `stretch`. The piece from the first a must reach the last a. Is that enough? Step until the brace moves.
5. When does the brace stop moving, and what do we know about the piece then?
6. Step to the start at c. What sits before it? Can moving the end fix that?
7. Why is the shortest piece from each start the only one worth keeping?
8. Show `whole`. The piece is closed. Why can't we keep it?
9. Show `pick` at its start. Which piece would you take first, and why is that safe?
10. Step to the piece from 0 to 5. What would we lose by taking it?
11. We have the largest count. How does that answer the question for a smaller k?

## Traps

- **No stretching.** Using a letter's first copy to its last as the piece. Ask what the b inside needs. Put up the no-stretch picture, then let them run `crossing-pairs`.
- **Never looking left.** Stretching the end but not checking for a copy before the start. Ask what sits just before the first b. Let them run `crossing-pairs`.
- **Keeping the whole string.** Ask how long the piece from the first letter is, and what the rule says about that. Let them run `four-same`.
- **Taking pieces by where they start.** The long piece comes first and blocks two short ones. Ask what else fits inside it. Let them run `example-4`.

## Prerequisites

- Recording the first and last position of each letter in one pass.
- Sorting intervals by where they end.
- Saying why a greedy choice is safe, at least informally.
