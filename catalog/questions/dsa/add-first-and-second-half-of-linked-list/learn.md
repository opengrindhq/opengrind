## Pattern

Addition as on paper, on two halves of one list: copy the digits into an array, split it by its count, and add from the last digits with a carry.

## Key insight

An addition starts at the ones digit, which is the last digit of each half. A list only leads forward, but in an array any digit can be read at once. The sum's digits come out ones first, so each new node goes in front of the ones before it.

## Questions that lead there

1. Show `question`. Which number does each half stand for? Which half holds the middle node?
2. Why not turn each half into an integer and add those? What if a half has 50,000 digits?
3. Add 407 and 18 on paper. Which digits do you add first, and why not the first ones?
4. How would you reach those digits with no extra memory? What does walking from the head for every place cost with 100,000 nodes?
5. What could hold the digits so that any of them can be read at once? Show `copy`, then step through it up to the last digit.
6. The array holds five digits. How many go to the first half? Now show the last step of `copy`.
7. Where do `i` and `j` start? Show `columns`. Before each step, what will the total be, and what will be carried?
8. What does the second half add once it has run out?
9. `out` starts with the ones digit. How do you get a list that ends with it? Show `build`, then step through it.
10. When both halves have run out, could there still be something to write? Try 99 + 99, then show `last-carry` and step through it.
11. What if the sum starts with a zero? What if every digit is a zero? Show `zeros`, then step through it.
12. What does each node cost now, and what does the array cost in space?

## Traps

- **Splitting an odd list the wrong way.** Ask: "With three nodes, which half holds the middle one?" Let them run `odd-split-trap`.
- **Losing the last carry.** Ask what is left when both halves have run out. Let them run `carry-trap`.
- **Leading zeros.** Ask whether the answer may start with a zero. Let them run `leading-zero-trap`.
- **Dropping every zero.** Ask what the list holds when the sum is 0. Let them run `example-3`.
- **An empty list.** Ask what the list should hold when there is nothing to add. Let them run `empty-list`.

## Prerequisites

- Walking a singly linked list, and linking a new node in front of its head.
- Reading an array by position.
- Adding two numbers on paper, with a carry.
- Getting the ones digit and the tens digit of a number with division and remainder.
