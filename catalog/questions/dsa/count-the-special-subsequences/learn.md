## Pattern

Dynamic programming over stages: one running total for each stage a subsequence can be at.

## Key insight

A value only changes the total for its own stage. Every pick already there skips it or takes it, so the total doubles. Then the picks at the stage before enter with it, or a 0 starts one alone.

## Questions that lead there

1. Show `question`. Why are there three answers here, when the values spelled are almost the same?
2. Read the array from left to right. What shapes can an unfinished pick have?
3. Show `picks`, at the start. A 2 comes first. Can it ever be kept?
4. Step to the second 0. What can the old pick do with it? What can the 0 do alone?
5. Step to the second 1. Which picks can take it, and why does the old one stay in the column?
6. Step to the end. How long would these columns get for 100,000 values?
7. What do we need to know about a column to say how many picks it gains?
8. So what would you keep in place of each column? Show `totals`, then step through it. Before each step, ask for the sum.
9. Why does a 1 leave the other two totals alone?

## Traps

- **Not doubling the old total.** Ask: "A special pick ends in a 2, and another 2 arrives. What can it do?" Let them run `extra-twos`: adding without doubling gives 3, not 7.
- **Forgetting that a later 0 can start a pick.** Ask how many picks of only 0s two 0s make. Let them run `example-1`: doubling without adding 1 for the second 0 gives 2, not 3.
- **Multiplying the choices for all 0s, 1s and 2s.** It ignores the order. Let them run `example-3`, where the 0 at index 3 comes after both 1s: it gives 63, not 21.
- **Leaving out the modulus.** Small tests pass. Let them run `stacked-blocks`.

## Prerequisites

- What a subsequence is, and that positions tell two of them apart.
- Why n things that can each be kept or skipped give 2^n choices.
- Taking a remainder after each sum, to keep numbers small.
