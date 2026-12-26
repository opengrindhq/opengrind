## Pattern

Greedy after sorting: leave the smallest piles to the third participant, then take every other pile of the rest.

## Key insight

Each pile of yours needs its own pile at least as large beside it. So of the 2 largest piles at most 1 can be yours, of the 4 largest at most 2, and so on. Taking every other pile reaches that limit everywhere.

## Questions that lead there

1. Show `question`. Can the largest pile, 10, ever be yours?
2. So what is the best pile you can get in the first round, and which pile must be in the round with it?
3. The third participant takes a pile as well. Which one costs you the least?
4. With those three gone, what is the question about the piles left? Show `rounds`, then step through it.
5. Look at the third participant's row at the end. Which of the nine piles are in it?
6. How much scanning does this take for 100,000 piles?
7. What could you do once, at the start, so nothing needs a scan?
8. Show `every-other`, then step through it. Which positions hold your piles?
9. Of the 4 largest piles, how many can be yours at most? Of the 6 largest?
10. What if each round were three neighbours instead? Show `near-miss`, then step through it. Which piles were given away for nothing?

## Traps

- **Three neighbours per round.** Ask: "Which piles does the third participant end up with?" Let them run `consecutive-trap`.
- **Adding up the first participant's piles.** Ask: "In a pair, is the smaller or the larger one yours?" Let them run `take-largest-trap`.
- **Walking down from the top and not stopping after n rounds.** Ask: "How many piles should you hold at the end?" Let them run `already-sorted`.
- **Skipping the sort.** Ask: "Are the first n piles the smallest ones?" Let them run `example-1`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list two positions at a time.
- Saying why a greedy choice is safe, at least informally.
