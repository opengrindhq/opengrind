## Pattern

Divide and conquer: split the numbers into odd and even, and build each half from a smaller answer.

## Key insight

An odd and an even number never have a whole number halfway between them. So only the order inside each block matters, and a stretched copy of a good list is still good.

## Questions that lead there

1. Show `question`. Why is the first small list refused and the second one fine?
2. How would you find a good list with no cleverness at all? How many orders is that for 10 numbers?
3. Pick an odd number and an even number. What is halfway between them? Try another pair, then show `halves`.
4. So where could you put the odd numbers and the even numbers, so that a pair from different groups never matters?
5. What if each group is simply in increasing order? Show `sorted-blocks`, then step through it.
6. You have a good list of small numbers. How can you turn it into a list of only odd numbers? Of only even numbers?
7. Does the rule still hold after that? Show `copies` and follow the three numbers down.
8. What is the smallest good list you can start from?
9. What do you do each round, and when do you stop? Show `grow`, then step through it.
10. In the last step 7 and 8 are too big. Why is it safe to leave them out?

## Traps

- **Leaving each block in increasing order.** Ask: "Look at the first three odd numbers. Is one of them halfway?" Let them run `trap-six`.
- **Cutting the list to length.** Keeping the first n values keeps some that are too big and loses some that belong. Ask which values must go. Let them run `trap-six`.
- **Placing both copies of x side by side.** That mixes odd and even, and the list comes out in increasing order. Let them run `three`.
- **Checking only neighbours.** Ask how far apart the two partners of a bad number can stand.

## Prerequisites

- Lists, and building a new list from an old one.
- Odd and even numbers, and what their sums look like.
