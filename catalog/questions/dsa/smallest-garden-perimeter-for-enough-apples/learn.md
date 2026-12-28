## Pattern

Binary search on the answer: try a size, check whether it is enough, and rule out every size on one side of it.

## Key insight

A bigger plot always holds more apples. So the plots split once, into too few and enough, and one formula tells you which side any plot is on.

## Questions that lead there

1. Show `question`. How many apples are in the blue plot? Is that enough for 61?
2. A plot of side 3 reaches 1.5 steps from the middle. Does it hold any tree that a plot of side 2 misses?
3. So the plot grows by a whole step on every side. Which trees does that add?
4. How many apples are on one ring, without visiting every tree? Show `one-ring`, one stage at a time.
5. Ring 2 has 12 apples on each side. What does a side of ring r hold, and so what does the ring hold?
6. How would you use that to find the smallest plot? Show `add-rings`, then step through it.
7. How many rings would 10^15 apples take?
8. If one plot is enough, what do you know about every bigger plot? Show `one-split`, one stage at a time.
9. The rings add up to 12 × (1² + 2² + ... + r²). What is that in one formula?
10. You try one half-width and it holds too few. Which half-widths are settled? What if it holds enough?
11. How do you find a half-width that is surely enough? Show `double-up`, then step through it.
12. Which half-width should you try next? Show `halve-plots`, then step through it.
13. When `mid` is enough, why does `high` move onto `mid` and not below it?

## Traps

- **Asking for more than needed.** Ask: "If a plot holds exactly the apples you need, is it big enough?" Let them run `exact-sixty`, where a check with > returns 24 instead of 16.
- **Setting the top of the range too low.** Ask how many apples the largest half-width in their range holds. Let them run `limit-apples` with a top of 50,000. That plot holds only half of what is needed.
- **Counting in 32 bits.** In a language with fixed-size integers, ask how large the count gets. Let them run `limit-apples`.
- **Counting the corner trees twice.** Four full sides of ring 1 give 16 apples, but the ring holds 12. Ask which trees were counted twice. Let them run `just-over-168`, where the extra apples stop the plot one ring early.
- **Returning the wrong length.** The search finds half of the side. Ask how the perimeter follows from it. Let them run `smallest-need`.

## Prerequisites

- Binary search on a sorted list.
- The sum of the first r squares, or the patience to derive it.
