## Pattern

Interval dynamic programming. Each range's score and best score are built from ranges one number shorter, and a query then reads one value.

## Key insight

Just before the last round, two numbers are left: the score without the last number and the score without the first. So a range's score is one XOR of two shorter scores. The best inside a range either starts at its first position or lies in the range without it.

## Questions that lead there

1. Show `question`. How do you find the score of one list? Work out `[3, 5, 9]` by hand.
2. Is the whole range always the best piece of itself? Try the first query.
3. How would you answer a query with no cleverness? Show `every-piece`, then step through it. What do the orange cells say?
4. Run the rounds once on the whole list. What do the numbers on the way stand for? Show `rounds`, then step through it.
5. Which two numbers are left just before the last round? So how does a range's score come from shorter ranges?
6. In what order must the ranges be scored, so both shorter ones are ready? Show `scores`, then step through it.
7. The query wants the best piece inside the range. Where can that piece start? Show `bests`, then step through it.
8. Which earlier rows does a new row read? What does that say about memory, and about when to answer a query?

## Traps

- **Scoring only the whole range.** Ask whether a shorter piece could score higher. Let them run `whole-range-trap`.
- **Forgetting the pieces that start later.** Ask what happens to the best from the row below. Let them run `example-1`.
- **Looking only at the piece that ends at the last position.** The best that starts at the first one may end earlier, so it needs a running maximum. Let them run `whole-range-trap`.
- **Taking the XOR of all the numbers as the score.** Ask how often the middle number is used in the rounds on three numbers. Let them run `example-1`.
- **Answers in the wrong order.** Grouping the queries by first position changes the order they are met in. Let them run `example-2`.

## Prerequisites

- XOR of two integers.
- A running maximum.
- Filling a grid of answers from smaller ranges to larger ones.
