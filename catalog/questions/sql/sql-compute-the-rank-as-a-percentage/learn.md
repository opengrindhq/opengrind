## Pattern

Rank each row inside its own group, then turn the rank into a share of the other rows.

## Key insight

With equal scores sharing a rank, and numbers skipped after a tie, the rank minus one is the number of singers who scored lower. Divide it by the number of other singers in the part. One window function does the whole sum, and gives 0 to a singer alone in a part.

## Questions that lead there

1. Take Ada in alto. Who are the other alto singers, and which of them scored lower? (picture: auditions)
2. Cy has the same score as Ada. Does Cy count as lower? What is Ada's percentile? (picture: auditions)
3. Gus is the only tenor. How many others are there to divide by, and what does the task say to give? (picture: auditions)
4. We want this count for every row at once. What makes one list for each part, and what puts the lowest score first? (picture: ranked)
5. Ada and Cy share rank 2, and Bea is rank 4. What does the rank minus one count? (picture: ranked)
6. If every row gets its own number, what happens to Cy? If no number is skipped after the tie, what happens to Bea? (picture: ties)
7. How do you get the number of others from the size of the part? What does Gus get from the division? (picture: divided)
8. What does `PERCENT_RANK` divide, and what does it give for a list of one row? (picture: divided)
9. What goes wrong with whole numbers, and what goes wrong when you divide by the size of the part? (picture: slips)
10. The ranking sorts by score. What puts the finished rows in the order the task asks for? (picture: answer)

## Traps

- **Splitting a tie.** They give each singer their own number, so one tied singer counts as lower than another. Ask: "Do two singers with the same score get the same percentile?" Let them run `tied-scores`.
- **Counting scores, not singers.** They use a rank with no gap after a tie, so the singer above the tie has too few below. Ask: "How many singers are below Quin, and how many different scores?" Let them run `tied-scores`.
- **Dividing by the whole part.** They divide by the size of the part, so the top singer gets less than 1. Ask: "How many other singers is Vic compared with?" Let them run `top-and-bottom`.
- **Dividing whole numbers.** The fraction is dropped. Ask: "What does one divided by three give in your query?" Let them run `four-in-line`.
- **Forgetting the singer alone in a part.** Dividing by zero gives NULL, not 0.00. Ask: "What does Ned get as the only tenor?" Let them run `lone-singer-part`.

## Prerequisites

- What a window function is, at least in outline.
- Counting the rows of a group.
- Dividing whole numbers as real numbers, and rounding the result.
- Ordering by more than one column.
