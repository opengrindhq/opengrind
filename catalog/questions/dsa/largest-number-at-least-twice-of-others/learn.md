## Pattern

Running extremes: when only the largest few values can matter, keep those in slots and read the list once.

## Key insight

A bigger value has a bigger double. So if the largest value is at least twice the second largest, it is at least twice every other number too. One comparison decides the answer.

## Questions that lead there

1. Show `question`. Which value is the largest, and what must be true of it?
2. Show `hardest-to-beat` with the list only. How would you check 9 against the others, with no cleverness at all?
3. Step to the doubles. Which of these is the hardest for 9 to reach?
4. If 9 reaches 8, do we still need to check 4 and 6? Step to the crossed-out doubles.
5. Step to the end. Why isn't the answer 3, where 9 sits in the ordered copy?
6. Sorting put every value in order. How many of them did we read?
7. What would you have to remember to find those in one pass?
8. Show `two-slots`, then step through it. When 9 arrives, where does the 2 go?
9. When 4 arrives, why can 2 be crossed out for good?
10. What does the orange line mean, and what must the largest column do at the end?
11. Show `falls-short`, then step through it. Why can't some other number be the answer instead?

## Traps

- **Comparing with the smallest.** Ask which number has the biggest double. Let them run `middle-trap`.
- **Requiring strictly more than twice.** Ask what the question says about a value that is exactly twice. Let them run `exactly-twice`.
- **Throwing the old largest away.** Ask: "A new largest arrives. What is the old one now?" Let them run `rising-no`.
- **Returning the index in the sorted copy, or the value itself.** Ask what the question wants back. Let them run `example-4`.

## Prerequisites

- Looping over a list with its indices.
- Keeping the largest value so far.
