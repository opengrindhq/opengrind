## Pattern

Simulation on a grid, with a flood fill each day to find the regions.

## Key insight

Each region has two counts. The clean cells it threatens decide which region to pick. The sides it shares with them are the walls to pay for.

## Questions that lead there

1. Show `question`. How would you tell which infected cells belong to the same region?
2. Which clean cells would each region infect tonight?
3. Could you work out the answer without playing the days? What does today's choice change about tomorrow?
4. Show `sides`. How many clean cells does this region threaten? How many walls do you think it needs?
5. Step through `sides`. Why does the middle cell get more than one wall, but only one place on the list?
6. Which of the two counts picks the region, and which one goes into the answer?
7. Show `days`. On the first day, two regions tie. Which one do you wall in, and how does the order you scan the grid settle it?
8. Step once. What happened to the other three regions during the night?
9. Before the next step: how many regions are there now, and can you reuse yesterday's counts?
10. What should a walled-in cell hold, so that it never spreads and never gets another wall?
11. When do you stop?

## Traps

- **Adding clean cells instead of shared sides.** The total comes out too low, 2 instead of 6. Ask how many ways the virus can enter one clean cell. Let them run `trap-two-pockets`.
- **Letting a later region win a tie.** Using "at least as many" gives 3 instead of 4. Let them run `trap-reading-order`.
- **Picking the region with the most cells.** A big region may have few clean neighbours. This gives 8 instead of 6. Let them run `wide-two-rows`.
- **Counting the walls after the others have spread.** The clean cells are gone by then, so the walls come out as 0 instead of 2. Let them run `diagonal-pair`.
- **Building walls against walled-in cells.** A side next to a walled-in region already has its wall. Counting it again gives 8 instead of 7. Let them run `example-3`.

## Prerequisites

- Visiting a connected group of cells on a grid with a stack or recursion.
- Sets, to keep each cell once.
