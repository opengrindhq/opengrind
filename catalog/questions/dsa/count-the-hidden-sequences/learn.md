## Pattern

Prefix sums in one pass, keeping the lowest and the highest total reached.

## Key insight

A larger first value lifts the whole sequence by the same amount. So walk once from 0 and keep the lowest and highest points, `low` and `high`. The first value can be anything from `lower - low` to `upper - high`. Both `low` and `high` begin at 0, because the first value is part of the sequence.

## Questions that lead there

1. Show `question`. If the first hidden value is 0, what are the other three? Do they all fit?
2. So what decides the whole sequence? What are we really counting?
3. How could you count them with no clever idea? Show `try-starts`, then step through it.
4. Why do the first ones fail, and why do the last ones fail?
5. Write out the sequences from 0 and from 3. What changed between them, and what didn't?
6. So how many walks do you need? Which two of its points tell you whether all of them fit?
7. Show `walk`, then step through it. Why do `low` and `high` begin at 0?
8. Show `slide`. How far left can the walk go before it breaks the rule? Step once to check.
9. And how far right? Step again. Now count the first values that are left.
10. What does your formula give when the walk is taller than the range? Try the third example.

## Traps

- **Leaving out the starting 0.** Ask whether the first hidden value must be in the range too. Let them run `lone-step`.
- **Checking only the last value.** Ask what happens in the middle of the walk. Let them run `example-2`: it ends at 2 but sinks to -4 on the way.
- **Returning a negative count.** Ask what it means when the smallest first value is above the largest. Let them run `example-3`.
- **Forgetting to count both ends.** Ask how many integers there are from 4 to 4. Let them run `example-4`.
- **A 32-bit total in C++ or Java.** Ask how far 100,000 steps of 100,000 can go. Let them run `overflow-large`.

## Prerequisites

- Arrays and a single pass over them.
- Adding and subtracting negative integers.
- Keeping the smallest and largest value so far in a loop.
