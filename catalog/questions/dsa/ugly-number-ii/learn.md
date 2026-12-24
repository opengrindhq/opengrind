## Pattern

Three pointers into one growing list, where the list is built from its own earlier members. It is a small case of dynamic programming, and works like merging three sorted lists.

## Key insight

Every ugly number after 1 is an earlier ugly number times 2, 3 or 5. The list times 2 rises, and so do the list times 3 and the list times 5. So the next ugly number is the smallest of three products: the first one not yet taken in each row.

## Questions that lead there

1. Show `question`. What makes 7 not ugly, when 6 and 8 are?
2. How would you find ugly number `n` with no cleverness at all? Show `each-integer`, then step through it.
3. Ugly number 1,690 is about 2.1 billion. How many integers would that test?
4. Take an ugly number, say 12, and divide it by 2. Is the result ugly? Does that work for every ugly number after 1?
5. So where does each new ugly number come from?
6. Write the list times 2 as a row. If the list rises, what can you say about the row?
7. With three such rows, how many products do you have to compare to find the next number? Show `three-rows` at its start, then step through it.
8. At the fifth step, two rows offer 6. How many times should it be listed, and which rows move on?
9. What must the code remember about each row?

## Traps

- **Moving only one pointer on a tie.** Let them run `tied-candidates`. Ask what that row offers on the next step if it stays on 6.
- **Forgetting the factor 5.** Let them run `five-trap`. Ask which factors are allowed.
- **Multiplying only the newest number.** From 2, that gives 4, 6 and 10, and 3 is skipped. Let them run `three`. Ask which earlier number still has a product to give.

## Prerequisites

- Lists and indices.
- Prime factors of a number, and dividing out a factor.
- Merging two sorted lists by comparing only their first items.
