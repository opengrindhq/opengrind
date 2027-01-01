## Pattern

Count by size and top-left cell, then replace the loop over sizes with closed-form sums.

## Key insight

A square of size `k` can't start in the last `k - 1` rows or columns. That leaves `(N - k + 1) × (M - k + 1)` starting cells, and the losses over all sizes add up by formula.

## Questions that lead there

1. Show `question`. What two things tell you exactly which square you mean?
2. Take size 2 in this grid of 3 rows and 5 columns. In which rows can its top-left cell be? In which columns?
3. Show `one-size`, then step through it. How many starting cells does size `k` have in a grid of `N` rows and `M` columns?
4. Which size is the last one that fits?
5. How many steps is that when both sides are a billion, and there are 100,000 grids?
6. Suppose every size could start in every cell. What is the count then? Show `whole-sum` at its first step.
7. How many rows and how many columns does each size lose? What do those add up to over all sizes?
8. Step to the lost rows and columns. Which cells did we take away twice, and what shape do they make?
9. Step to the end. Which two sums need a formula, and do you know them?
10. How big can these values get, and what does that change in C++ or Java?

## Traps

- **Running to the larger side.** Ask: "How many rows can a size 4 square start in when there are only 2?" Let them run `wrong-bound-trap`.
- **Dividing by 6 after the modulo.** The reduced value need not be a multiple of 6 any more. Let them run `max-square`.
- **A negative result.** In C++ and Java, two reduced values can subtract to below zero, and `%` keeps the sign. Let them run `random-sizes`.
- **Adding no corners back.** Ask which cells sit in both a lost row and a lost column. Let them run `square-board`.

## Prerequisites

- Multiplying independent choices.
- The sum of 1 to n.
- Remainders under addition and multiplication.
