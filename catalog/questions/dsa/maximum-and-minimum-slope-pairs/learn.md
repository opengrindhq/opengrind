## Pattern

One pass over neighbouring pairs, keeping two records: the largest slope so far and the smallest so far.

## Key insight

On the same run, the larger rise is the larger slope. Multiply each rise by the other slope's run, and both slopes stand on one shared run. This is called cross-multiplying. The products are integers, so nothing is rounded. Both runs must be above zero first.

## Questions that lead there

1. Show `question`. How many slopes do four points give? How many do `n` points give?
2. What is the simplest way to compare two slopes?
3. Show `decimals`, then step through it. Why do two different slopes come out equal?
4. Which two integers describe a slope without losing anything?
5. Two slopes have different runs. What would make them easy to compare?
6. Show `same-run`, then step through it. What was each rise multiplied by?
7. Show `exact`, then step through it. By how much do the two rises differ?
8. As you walk the pairs, what do you need to remember?
9. A pair goes left, so its run is below zero. How can you write the same slope with a run above zero?
10. Show `scan`, then step through it. What happens at the tie, and why?
11. Show `last-tie`, then step through it. Which symbol in each comparison let a tie take the record?

## Traps

- **Dividing to get decimals.** Ask: "Can two different slopes round to the same decimal?" Let them run `float-trap`.
- **Replacing a record on a tie.** Ask: "The task says the first pair. What does your comparison do when two slopes are equal?" Let them run `collinear-four`.
- **Leaving a run below zero.** Ask: "What does multiplying by a number below zero do to a comparison?" Let them run `leftward-run`.
- **Products too big for the type.** Ask: "How large can a rise times a run get?" In JavaScript, plain numbers fail on `float-trap`. In C++ and Java, 32-bit products fail on `extreme-jumps`.

## Prerequisites

- Reading a list in one pass and keeping a record.
- Slope as rise over run.
- How large a number each integer type can hold.
