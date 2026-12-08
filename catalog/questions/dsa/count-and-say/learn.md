## Pattern

Repeat one step many times, where each step turns a string into the next string.

## Key insight

Each term depends only on the term before it, so the answer is a loop: start from the first term and apply the step n - 1 times. Inside one step, a run is closed only when the next digit differs, and the count for the next run starts again at one.

## Questions that lead there

1. How many times must the step run to reach term n from term 1?
2. For the digits "3322251", which runs are there, and how long is each one?
3. When does a run end, and what do you write for it?
4. What value should the count hold when a new run starts?
5. Where does the last run get written, since no different digit comes after it?
6. Why is a loop easier to get right than a formula here?

## Traps

- **Keeping the count from the last run.** A count that is never reset adds up across runs, so the terms go wrong from term 4 on. Ask: "What is the count when the second run starts?" Let them run `term-six`.
- **Dropping the last run.** The last run ends at the end of the string, not at a different digit. Let them run `term-three`.

## Prerequisites

- Walking a string one character at a time.
- Turning a number into text and back.
