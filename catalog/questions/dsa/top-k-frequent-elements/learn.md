## Pattern

Count with a hash map, then use each count as a position: a bucket sort by how often a value appears.

## Key insight

No count can be larger than the length of the list. So there can be one bucket for each possible count, and every value goes straight to its place with nothing compared.

## Questions that lead there

1. Show `question`. Could you name the most frequent value after reading only half the list?
2. What would you keep while you read the list, so that each number is handled once?
3. Show `count-then-sort`, then step through it. Once the counts are done, what does the sort do?
4. Which of the sorted values did we need? What was the work on the others for?
5. The list has 7 numbers. What is the highest count any value could have?
6. If you had one bucket for each possible count, where would a value with count 3 go? Show `place`, then step through it.
7. Two values have the same count. What happens to them?
8. Where are the most frequent values now? Show `read`, then step through it.
9. When you take a value, how do you know nothing still waiting appears more often?
10. When can you stop, and what did you never have to put in order?

## Traps

- **Taking the first values seen.** Ask: "Does the first value you meet have to be the most frequent?" Let them run `trap-first-seen`.
- **Taking the largest values.** Ask: "Does a large value have to appear often?" Let them run `trap-largest-value`.
- **One bucket too few.** Ask: "If every number is the same, which bucket does it need?" Let them run `all-equal`.
- **Reading past k.** Ask: "How many values should come back, and where do you check?" Let them run `stop-at-k`.

## Prerequisites

- Counting with a dictionary or map, and what a lookup costs.
- Lists indexed by position, and a list of lists.
- What sorting costs.
