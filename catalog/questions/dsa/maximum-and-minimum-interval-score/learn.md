## Pattern

Reduce the score to one count, then ask for the largest and smallest count that is possible.

## Key insight

The score depends only on how many values are inside. An interval can always hold all `n` values, or none, so the answer is `n` and `-n`.

## Questions that lead there

1. Show `question`. How many values are inside the band, and how many are outside? So what is the score?
2. `X` and `Y` can be any integers. Which ends are worth trying, and why is nothing lost by skipping the rest?
3. Show `every-interval`, then step through it. Which intervals score the same? What do they share?
4. If `k` of the `n` values are inside, what is the score?
5. What happens to the score when one more value moves inside?
6. What is the most values an interval can hold? Which `X` and `Y` do it? Show `all-or-none` up to the largest score.
7. What is the fewest? Where would you put that interval? Now show the smallest score.
8. Does the answer change if the values change but the length stays the same?

## Traps

- **Sitting on the most common value.** Ask whether one interval can hold values that differ. Let them run `distinct-values`, where this gives -2 instead of 4.
- **Using only the array's values as ends.** Ask whether an interval must hold something. Let them run `example-3`, where the smallest score comes out as 1 instead of -1.
- **Giving 0 for an interval that holds nothing.** Ask what each value outside does to the score. Let them run `single-value`, where the smallest score is -1, not 0.
- **Sorting first.** It gives the right answer, but ask which value the answer uses.

## Prerequisites

- Arrays and a single pass over them.
- Intervals with both ends included.
