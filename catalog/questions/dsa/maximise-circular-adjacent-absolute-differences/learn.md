## Pattern

Greedy on sorted values: take from the two ends in turn, and show the total can't be larger by counting how each value is used.

## Key insight

A gap adds its larger end and takes away its smaller end. Each value is in two gaps. So large values should sit between small ones, where they are added both times.

## Questions that lead there

1. Show `question`. Which pairs are neighbours here? What about the last number and the first?
2. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
3. Why can one number stay at the top? How many orders would ten numbers have?
4. Write the gap between 5 and 1 without the absolute value sign. Which number is added, and which is taken away?
5. How many gaps does each number belong to?
6. Which numbers would you like added both times? What must their neighbours be like?
7. How would you fill the spots to get that? Show `fill-circle`, then step through it.
8. With an odd count, where does the middle number end up, and what does it do to the total?
9. Show `add-gaps`, then step through it. How many cells are added, and how many taken away? Would another order change those two counts?
10. So could any order beat this one?

## Traps

- **Keeping the sorted order.** Ask how far apart its neighbours are. Let them run `two-pairs`: it gives 18, and the answer is 36.
- **Forgetting the gap from the last spot to the first.** Let them run `example-3`: it gives 8, and the answer is 16.
- **Adding up the order given.** The task is to choose the order. Let them run `example-4`: it gives 12, and the answer is 16.
- **Using a formula that counts the middle value as large.** Twice the larger half minus twice the smaller half must leave the middle out. Let them run `falling-five`: counting it gives 26, and the answer is 12.

## Prerequisites

- Sorting a list.
- Wrapping an index back to 0 with the remainder operator.
