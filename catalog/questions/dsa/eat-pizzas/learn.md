## Pattern

Greedy with an exchange argument: sort, then plan every odd day before any even day.

## Key insight

An even day spends the pizza above its gain. If it is planned just before an odd day, swap the two: the odd day gains the pizza that would have been spent. The total never drops, so all the odd days can go first.

## Questions that lead there

1. Show `question`. On an even day, what happens to the heaviest pizza of the four?
2. How many heavy pizzas does an odd day use up? How many does an even day use up?
3. Which pizzas should fill the rest of each four?
4. Does day 2 have to be planned before day 3?
5. Try the days in the order of their numbers. Show `in-calendar-order`, then step through it. Which pizza was wasted, and who could have gained it?
6. How could we try every order? Show `every-order`, then step through it. Why is the last day's gain the same whichever kind it was?
7. When a box had two boxes to choose from, which colour won?
8. Take three pizzas in a row, one even day and one odd day. What does the total become if the two days swap?
9. So what order do we need? Show `odd-days-up-front`, then step through it.
10. What does the sort cost, and how large can the total get?

## Traps

- **Planning the days in calendar order.** Day 2 spends a pizza that day 3 could gain. Let them run `example-4`, which gives 34 instead of 36.
- **Forgetting the spent pizza.** Ask who eats the heaviest pizza of an even day. Let them run `trap-descending`, which gives 17 instead of 16.
- **Planning the even days first.** Ask which pizza that spends. Let them run `eight-increasing`, which gives 33 instead of 34.
- **A 32-bit total.** In C++ or Java the sum overflows on `large-all-max`, where it should reach 5 billion.

## Prerequisites

- Sorting a list from largest to smallest.
- Reading a grid where each box is worked out from earlier boxes.
