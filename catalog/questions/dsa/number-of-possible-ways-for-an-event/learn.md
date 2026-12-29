## Pattern

Counting by cases: group the outcomes by one number that decides everything else, count each group as a product of separate choices, then add.

## Key insight

Once you know how many bands there are, who is in them no longer matters for the scores. So count the splits into k bands, give those bands different stages in turn, and give each one a score.

## Questions that lead there

1. Show `question`. How many bands does each event have? Which stages get no score?
2. How would you count the events with no cleverness at all? Show `every-placement`, then step through it. How many ways can the jury score each box?
3. How many placements would there be for 15 performers on 15 stages?
4. Look at the finished grid. What decides the number in a box?
5. If there are exactly k bands, which three separate choices make an event?
6. The hard one is splitting the performers. Show `add-performer` with only the first row. When D arrives, what can D do?
7. Show the rest. How many ways are there to join, and how many to start a band? Could two rows give the same split?
8. Show `fill-splits` and step through it. Which two boxes does each box read? Which one is multiplied, and by what?
9. Why does the code fill its one list from the right?
10. The bands now need stages. How many can the first band pick from? And the second? Show `add-up`, then step through it.
11. Why do the scores stay the same for each band when the stages run down?
12. Why does the sum stop at three bands here?

## Traps

- **Choosing the stages as a set.** It says which stages are used, but not which band is on which. Ask whether A and B can swap stages. Let them run `two-stages-square`.
- **Scoring the empty stages.** Multiplying by y once for every stage counts scores nobody gets. Ask who a score on an empty stage would go to. Let them run `example-1`.
- **Filling the list from left to right.** The new performer is then added twice. Ask which number a box needs on its left, the old one or the new one. Let them run `three-by-three-two-scores`.
- **Summing up to the number of stages.** With more stages than performers, that reads past the end of the counts. Let them run `more-stages-than-performers`.
- **Leaving out the remainder.** The products pass 64 bits. Let them run `max-everything`.

## Prerequisites

- Multiplying separate choices, and adding separate cases.
- Filling a list where each number is worked out from earlier ones.
- Taking a remainder at every step without changing the final remainder.
