## Pattern

Interval scheduling on intervals we first have to find: each letter gives at most one, and we pick the best set that doesn't overlap.

## Key insight

A good substring with a letter in it must cover that letter's first copy to its last, and the same goes for every letter inside. Stretch until nothing is missing, and that is the smallest good substring from there. So at most 26 candidates matter.

## Questions that lead there

1. Show `question`. Take the letter `x`. What stretch must a good substring with `x` in it cover?
2. Is that stretch good as it stands? Which letter inside has a copy outside?
3. Show `widen`, then step through the span of `x`. When does it stop stretching, and how do we know?
4. Now start from `y`. What sits to its left? Step on, and ask why no good substring can start there.
5. Is anything lost by dropping it? Which letter already gave the smallest good substring with `y` in it?
6. How many candidates can there be, however long the string is?
7. Show `pick`. The spans are sorted by where they end. Why does that help when we add one?
8. Step to the second span. Its count ties with the best set without it. Which one does the statement want?
9. Step to the last span. Which box of the table holds the best set it can join?

## Traps

- **Raw spans.** Using a letter's first-to-last stretch as it stands. Ask whether the span of e holds every f. Let them run `efebf`.
- **Never looking left.** Stretching right but not checking for a copy before the span. Ask what sits just before the first b. Let them run `abab`.
- **Stretching only once.** The letters that the stretch pulls in need checking too. Ask what the c it pulls in needs. Let them run `widen-chain`.
- **Count only.** Forgetting the total length on a tie. Ask which of two choices with the same count is wanted. Let them run `tie-by-length`.

## Prerequisites

- Recording the first and last position of each letter in one pass.
- Sorting intervals by where they end.
- Building a table where each entry uses earlier ones.
