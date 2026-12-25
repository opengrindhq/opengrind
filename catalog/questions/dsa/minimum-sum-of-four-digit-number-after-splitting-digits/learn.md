## Pattern

Greedy: give the places that count the most to the smallest digits.

## Key insight

A tens digit counts ten times and a units digit counts once. Two digits must take the tens places, so give them the two smallest.

## Questions that lead there

1. Show `question`. What are two different ways to build two numbers from these digits?
2. How would you find the smallest sum with no cleverness at all? Show `every-order`, then step through it.
3. Look at the green cells at the end. What do they have in common?
4. How much does a 5 add to the sum in a units place? And in a tens place?
5. Say one number has three digits and the other has one. Where could the front digit move so that it counts less?
6. So two digits must take the tens places. Which two would you pick? Show `tens-first`, then step through it.
7. Does it matter which number gets the 4 and which gets the 5?
8. What happens when some of the digits are zero? Show `zeros-in-front`.

## Traps

- **Cutting the ordered digits in half.** It puts the third digit in a tens place and the second in a units place. Let them run `sorted-adjacent-trap`, then show the picture neighbours.
- **Refusing a zero in front.** Ask what 09 is worth. Let them run `no-leading-zero-trap`.
- **Keeping the digits in the order given.** The digits may move, so cutting num as it stands isn't enough. Let them run `four-three-two-one`.

## Prerequisites

- Tens and units: what each digit of a number is worth.
- Sorting a few values.
