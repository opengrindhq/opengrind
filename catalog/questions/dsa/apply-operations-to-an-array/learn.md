## Pattern

A simulation: apply the rules in the order the statement gives, then tidy the result in a second pass.

## Key insight

The steps depend on each other, so the array has to be updated as you go. Each cell can be doubled at most once, because only its own step doubles it. An earlier step may set it to zero, but a doubled cell is never doubled again. Zeros are moved once, at the end. During the merge pass they stay in place and take part like any other value.

## Questions that lead there

1. Which pairs does step `i` look at? Which of them did an earlier step already change?
2. Can a value be doubled twice in the same pass? Why or why not?
3. What happens to a pair of zeros when the step looks at it?
4. Why would moving the zeros early be risky?
5. Once the merges are finished, what do you still need to produce, and how many zeros are left over?

## Traps

- **Moving the zeros first.** Ask: "After you remove a zero, which values sit next to each other?" Let them run `zeros-first-trap`.
- **Comparing with the input.** Ask: "Which value does the middle pair see after the first merge?" Let them run `original-values-trap`.
- **Forgetting the length.** Ask: "How long must the answer be, and what fills the gap?" Let them run `two-zeros`.

## Prerequisites

- Arrays and index arithmetic.
- Reading a rule carefully and running it step by step.
