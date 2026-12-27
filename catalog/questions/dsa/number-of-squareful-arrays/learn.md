## Pattern

Dynamic programming over subsets. A state is the set of numbers used so far and the number placed last. The set is stored as a bitmask.

## Key insight

Two orders that used the same numbers and end on the same number can finish in exactly the same ways. So keep only how many there are. Equal numbers count as separate items until the end, where their swaps are divided out.

## Questions that lead there

1. Show `question`. Why does the second row fail?
2. How would you count the arrangements with no cleverness at all? Show `every-order`, then step through it.
3. Look at the two rows that work. Are they different arrangements?
4. If a value appears three times, how many times is each arrangement counted?
5. How many orders do 12 numbers have?
6. You are building a row from left to right. What do you need to know to choose the next number?
7. Show `same-finish`, one stage at a time. How can each of these two rows go on?
8. So what is the least you must remember about an unfinished row?
9. Show `used-and-last`, then step through it. What does one box count?
10. Stop where two orders land in one box. Why may we add them together?
11. Why is a row of the picture final by the time we take it?
12. Every number is used. What is still left to do to the total?
13. How could one number stand for a set, so it can index the table?

## Traps

- **Not dividing out equal numbers.** Ask: "If the two 7s swap places, is it a new arrangement?" Let them run `twin-pairs`.
- **Dividing by the count, not its factorial.** Ask how many ways three equal numbers can swap places. Let them run `zeros-only`.
- **Leaving 0 out of the squares.** Ask what two zeros add up to. Let them run `zeros-only`.
- **Checking the first number against a number that isn't there.** Ask what stands to the left of the first number. Let them run `lone-number`.

## Prerequisites

- Factorials, and why `c` items can be ordered in `c!` ways.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
