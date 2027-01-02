## Pattern

Start from the possible answer, not from the pairs. Count the values, then test each value by its factor pairs, largest value first.

## Key insight

The answer is a value in the array, and its factors come in pairs. The smaller factor is at most the square root of the value, and division gives the other one. So each value needs only a short search.

## Questions that lead there

1. Show `question`. Which values here are the product of two elements? Is 9 one of them?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. How many products is that for 10,000 elements? How many of the ten here were any use?
4. The answer has to be a value in the array. Could you start from that value instead?
5. Take 6 and pick 2 as one factor. What must the other be? How do you check both?
6. Trying 1, 2, 3 and on for 9, when can you stop? Why is there no need to try 4?
7. In which order should you go through the values, so that you can stop at the first one that works?
8. Show `factor-pairs`, then step through it. 3 times 3 is 9 and 3 is in the array. Why does 9 fail?
9. Which numbers in the grid were never tested, and why is that safe?

## Traps

- **Using one element twice.** Ask: "Where does the second 7 come from?" Let them run `self-pair-trap`.
- **Forgetting that the value can be its own factor.** Ask: "What is 1 times 7?" Let them run `one-and-seven`.
- **Stopping one test early.** Trying a factor only while its square is below the value never tries 2 for 4. Let them run `square-with-two`.
- **Going from the smallest value up and returning the first that works.** Ask: "Could a greater value work too?" Let them run `rising-ten`.

## Prerequisites

- Counting values with a hash map, and what a lookup costs.
- Division with a remainder, and what it means for one number to divide another.
