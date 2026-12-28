## Pattern

Fill the answer from the left with the smallest digit you can afford, and count what is in the way with a Fenwick tree.

## Key insight

The price of a digit is the number of digits still waiting in front of it. Digits already placed have gone ahead, so they cost nothing to pass.

## Questions that lead there

1. Show `question`. Two strings have the same length. Which place decides the smaller one?
2. How many swaps does it take to bring a digit from position 3 to the front, and why?
3. With 4 swaps, which digits could stand first? Which one do you want? Show `front-window`, then step through it.
4. The digit 2 appears twice. Which copy do you take, and why?
5. At place 2, why does the 7 stay when the 6 is smaller?
6. What is slow about this for 30,000 digits?
7. Say we never move anything, only cross out what is placed. What does a digit cost now? Show `price-walk`, then step through it.
8. The 6 costs 2, and later it costs 1. What changed?
9. Can we ever be left with no digit we can afford?
10. How could we count the waiting digits in front without walking over them? Show `fill-blocks`, then step through it.
11. Which blocks together cover the places in front of position 3? Show `block-prices`, then step through it.

## Traps

- **Charging the position in the whole string.** Ask: "The 2 is already in place. Does the 3 have to pass it?" Let them run `trap-2736`, then show the overcharge picture.
- **Taking the last copy of the smallest digit.** Ask which copy leaves more swaps for later. Let them run `repeat-digits`.
- **Stopping when the smallest digit is too dear.** Ask whether the next smallest might still fit. Let them run `tight-budget`.
- **Exchanging two distant digits in one go.** Ask what happens to the digits in between. Let them run `example-2`.
- **Forgetting to lower the counts when a digit is placed.** Ask what the blocks still think is waiting. Let them run `zeros-at-end`.
- **Turning the answer into an integer.** The leading zeros vanish. Let them run `zero-first-swap`.

## Prerequisites

- Comparing two strings place by place.
- Lists of positions, one for each digit.
- Powers of two and binary, for the lengths of the blocks.
