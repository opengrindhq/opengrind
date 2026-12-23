## Pattern

Boyer-Moore majority vote: one pass with a candidate and a count, where different values leave in pairs.

## Key insight

The majority value has more copies than all the other values together. If two different values leave as a pair, again and again, the majority can't run out.

## Questions that lead there

1. Show `question`. How many places must the answer fill? Can two values both fill that many?
2. How would you find it with no cleverness at all? Show `count-all`, then step through it. What does the second row waste?
3. How many reads could that take for 50,000 values?
4. Where do the copies of the answer go if you sort the list? Show `middle` and take its first step.
5. Can a block of more than half the places miss the middle one? Take the last step.
6. Can we do it in one read, without a sorted copy? Show `pairing`. If every other value takes one 8 away, what is left?
7. Two different values leave together. How many of them can be the majority?
8. We don't know the majority while we read. What are the two things we need to remember?
9. Show `vote`, then step through it. Before each step, ask what the count becomes.
10. The count is 0. Why is it safe to forget the old candidate?

## Traps

- **Taking the middle place without sorting.** Ask: "Where must the majority sit in an unsorted list?" Let them run `middle-index-trap`.
- **Returning the first repeat.** Ask whether the earliest repeated value has to be the most common one. Let them run `first-repeat-trap`.
- **Never replacing the candidate.** Ask what the first value proves about the answer. Let them run `late-majority`, which starts with 3 and ends with 5 as the answer.
- **Trusting the candidate with no promise.** Ask what the vote returns on `[1, 2, 3]`, and how to check it.

## Prerequisites

- Reading a list once while keeping a running count.
- Sorting a list and reading its middle place.
