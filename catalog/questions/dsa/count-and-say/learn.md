## Pattern

Repeat one step many times, where each step reads a string run by run and writes the next string.

## Key insight

Each term needs only the term before it, so start from term 1 and describe it n - 1 times. To describe a term, find where each run ends. Its length is end minus start, and the next run starts right there.

## Questions that lead there

1. Show `question`. Read the top row aloud. How does each thing you say turn into two digits below?
2. There are three 1s in the top row. Why do we never write a 3?
3. Can you write term 5 straight from the number 5? What do you need first?
4. So what does the call for n = 5 ask for, and where does the asking stop? Show `hand-back`, then step through it.
5. What do the waiting calls do while they wait? Could we start from term 1 instead?
6. How many times do we describe a term to get from term 1 to term n?
7. Within one term, when do you know how long a run is? Show `scan`, then step through it.
8. Where does the next run start? So can a digit be missed, or counted twice?
9. No different digit comes after the last run. How does it still get written?
10. What if we kept a running count instead of two positions? Show `carried-count`, and ask what went wrong at the last step.

## Traps

- **Keeping the count from the run before.** The terms go wrong from term 4 on. Ask: "What is the count when the second run starts?" Let them run `term-six`.
- **Dropping the last run.** It ends at the end of the string, not at a different digit. Let them run `term-three`.
- **Counting a digit everywhere in the term.** Only digits next to each other are one run. Ask them to read 1211 aloud. Let them run `example-1`.
- **Describing once too often.** Term 1 needs no step at all. Let them run `first-term`.

## Prerequisites

- Walking a string one character at a time.
- Turning a number into text and joining strings.
- For the first approach, a function that calls itself.
