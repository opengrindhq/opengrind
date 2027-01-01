## Pattern

Frequency counting: give each item a label, count the items under each label, then ask a question about the counts.

## Key insight

A number's digits have only one sum, so adding them once says which group it joins. One walk from 1 to n fills in every group's size.

## Questions that lead there

1. Show `question`. Which numbers from 1 to 10 share a group?
2. What do you need to know about the groups before you can answer?
3. How would you find the size of just group 1? Now how would you find all the sizes? Show `one-group`, then step through it.
4. Pick one column. How many times did we add up that number's digits?
5. Once you know that the digits of 11 add up to 2, which other groups could still hold 11?
6. So what could you keep, so that one look at each number is enough? Show `one-pass`, then step through it.
7. What is the highest digit sum for a number up to 10,000? What does that say about how you store the sizes?
8. The sizes are ready. What two things do you read from them? Show `ties`, then step through it.

## Traps

- **Counting every group.** Ask: "Does a group with only one number count when another has two?" Let them run `nineteen`.
- **Returning the largest size.** Ask whether the question wants how big or how many. Let them run `nineteen`.
- **Stopping before n.** The last number can change the answer. Let them run `example-1`, where 10 makes group 1 the only largest.
- **Losing the first digit.** A loop that stops while one digit is left never adds it. Let them run `example-3`.
- **Too few counters.** Digit sum 36 needs position 36, so the array needs at least 37 places. Let them run `limit-below`.

## Prerequisites

- Taking a number apart with remainder and whole division by 10.
- Arrays used as counters.
