## Pattern

Dynamic programming over subsets. A state is the set of numbers used so far and the number placed last. The set is stored as a bitmask.

## Key insight

Two orderings that used the same numbers and end on the same number can finish in exactly the same ways. So keep only how many there are.

## Questions that lead there

1. Show `question`. Why does the second row fail? Does it matter which number of a pair comes first?
2. How would you count the special orderings with no cleverness at all? Show `every-ordering`, then step through it.
3. How many orderings do 14 numbers have?
4. You are building a row from left to right. What do you need to know to choose the next number?
5. Show `same-finish`, one stage at a time. How can each of these two rows go on?
6. So what is the least you must remember about an unfinished row?
7. Show `used-and-last`, then step through it. What does one box count?
8. Stop where two orderings land in one box. Why may we add them together?
9. Three rows get crossed out. What do their sets have in common?
10. Why is a row of the picture final by the time we take it?
11. Every number is used. Which boxes make up the answer?
12. How could one number stand for a set, so it can index the counts?

## Traps

- **Allowing only larger multiples next.** Ask: "If 5 then 10 works, does 10 then 5?" Let them run `two-divisible`.
- **Placing a number twice.** Ask what stops a number from being chosen again. Let them run `two-divisible` without that check.
- **Remembering the set but not the last number.** Ask which number the next one will touch. Let them run `tail-trap`.
- **Forgetting the remainder.** Ask how large the count gets when every pair fits. Let them run `powers-fourteen`.

## Prerequisites

- Multiples, and testing for one with a remainder.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
