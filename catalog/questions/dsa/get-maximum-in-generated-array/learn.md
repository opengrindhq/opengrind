## Pattern

Dynamic programming in one pass: store each value in a list, so later values can read it, and keep the largest on the way.

## Key insight

From index 2 on, each value depends only on values to its left, at about half its index. So going from left to right works out each value once, and everything it reads is already in the list.

## Questions that lead there

1. Show `question`. Work out indexes 2 to 5 by hand. Which earlier indexes does each one read?
2. How could a function find the value at one index, using only the rules? Where does it stop?
3. Show `calls`, then step through it. How many times is index 2 worked out? Why?
4. What could you store so that index 2 is worked out only once?
5. Does any index ever read a value to its right? What is the furthest index that an odd index reads?
6. So in what order should you go? Show `in-order`, then step through it.
7. You return only the largest value. What do you compare each new value with?
8. Which index must the loop reach, and what happens when n is 0?

## Traps

- **Doubling at an odd index.** Ask which two values the rule adds at index 5. Put up the doubled picture, and let them run `n-six-trap`.
- **Stopping one short.** Ask where the largest value sits for n = 11, and whether the loop reaches it. Let them run `n-eleven-last-max`.
- **Forgetting n = 0.** Ask how long the list is when n is 0, and whether index 1 exists. Let them run `n-zero`.

## Prerequisites

- Reading and writing a list by index.
- Halving a whole number and dropping the remainder.
- Keeping the largest value seen so far.
