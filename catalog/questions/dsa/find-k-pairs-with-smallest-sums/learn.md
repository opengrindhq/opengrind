## Pattern

A k-way merge: many sorted rows, one candidate from each, and a min-heap that gives the smallest.

## Key insight

Along a row the sums never fall. So the smallest pair not yet taken is always at the front of some row, and nothing behind a front needs a look.

## Questions that lead there

1. Show `question`. Which pair has the smallest sum of all? How do you know without trying others?
2. With 100,000 values in each list, how many pairs are there? How many do we want?
3. Show `every-sum` at its start. Each cell is a pair. Why is the row of 12 already crossed out?
4. Step through it. After which row did the green cells stop changing? What was the rest of the work for?
5. Pick one row. What happens to its sums as you read right?
6. So before any pair is taken, which cell of each row could be the smallest? Show `fronts` at its start.
7. Step once. The pair at the front of a row was taken. Which pair stands at the front now?
8. Before the third step, ask: "Do we stay in this row or change?" Then step.
9. What happens when a row runs out? Step to where the heap gets shorter.
10. Look at the last step. Why is it safe to stop with so many blank cells?

## Traps

- **Following only the first row.** Ask: "Which fronts did you never look at?" Let them run `row-trap`.
- **Dropping repeats.** Ask whether a value that appears twice in a list makes two pairs. Let them run `repeated-pair`.
- **Forgetting the next pair.** Ask what stands at the front of a row once its front is taken. Let them run `single-row`.
- **Starting every row.** Ask how many rows can matter when k is small. Let them run `counting-up`.
- **Comparing by subtraction.** In a language with 32-bit integers, ask how far apart two sums can be. Let them run `sums-past-32-bits`.

## Prerequisites

- Sorted lists, and what sorting tells you about the values further along.
- Min-heaps: put a value in, take the smallest out.
