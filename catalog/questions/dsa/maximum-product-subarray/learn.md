## Pattern

One pass that keeps the best result ending at each place. Here it takes two numbers, the largest and the smallest product.

## Key insight

Multiplying by a negative value turns the order of the products round: the smallest becomes the largest. Every product in between stays in between. So the two ends are all you need from the place before.

## Questions that lead there

1. Show `question`. What would you do with no cleverness at all? Show `every-run`, then step through it.
2. When a run's product turns negative, is it finished? Look at the step where the best jumps to 40.
3. How many runs is that for 20,000 values?
4. Look down the last column of the full grid. How is each product there made from the column before?
5. Show `flip` up to the runs ending at the 2. The next value is -1. Which of the three products becomes the largest?
6. Now show the next row. What happened to the order? Where did the middle one land? Ask the same for a positive value, and show that row.
7. So which products can you forget, and which must you keep? Show the last stage.
8. One more run ends at each new value. Which one?
9. Show `walk`, then step through it. Before each step, ask which of the three boxes will be the largest.
10. What does the 0 do to both numbers? Why is the best still 12?

## Traps

- **Keeping only the largest product.** Ask what the next negative value would do to the product they threw away. Let them run `flip-trap`.
- **Starting the best answer at zero.** Ask for the answer when the list is one negative value. Let them run `lone-negative`.
- **Forgetting the value alone.** Ask where a run can start after a zero. Let them run `zero-then-positive`.
- **Changing the largest too early.** The new smallest needs the old largest. Ask which one their code reads, and let them run `example-4`.

## Prerequisites

- Signs of products: two negatives multiply to a positive.
- A subarray is neighbours only. A subsequence may skip values.
- Walking a list once while keeping a running value.
