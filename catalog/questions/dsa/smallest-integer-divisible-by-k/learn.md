## Pattern

A number built one digit at a time, where only its value against a fixed divisor matters for the next step.

## Key insight

The question only asks about divisibility by k. So the value only matters through what it leaves over after dividing by k, and that small leftover can be carried from one length to the next. The answer, if any, has at most k digits, because the leftovers must repeat after that.

## Questions that lead there

1. Write the first few repunits out. What does the next one look like compared with the last?
2. Could a repunit with a thousand digits be stored? Does the question need it stored?
3. If you only know what a number leaves over after dividing by k, can you tell what the next repunit leaves over?
4. How many different leftovers can there be? So how many lengths must you check before one repeats?
5. What does a leftover of zero mean for the answer?

## Traps

- **Looping one length short.** Ask: "Can the answer be as long as k itself?" Let them run `nine-length-equals-k`.
- **Testing the full number.** Ask what happens to the value after the number passes nineteen digits. Let them run `long-answer-wraps`.
- **Forgetting the no-answer case.** Ask what the loop returns when it finishes. Let them run `no-answer-for-four`.

## Prerequisites

- Modular arithmetic on small integers.
- Reasoning about a loop that must stop after a known number of steps.
