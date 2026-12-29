## Pattern

Backtracking: pick one part, go deeper, then take it back and try the next size. Keep the parts in order, so each way is built once.

## Key insight

Build each way from its smallest part up. Then the next part has two limits. It is no smaller than the last one, so nothing repeats. It is no bigger than an even share of what is left, because every later part is at least as big.

## Questions that lead there

1. Show `question`. Why is 4 + 1 + 1 not in the list to return?
2. How would you find every way with no cleverness at all? Once all but one part is picked, what must the last one be?
3. Show `orders`, then step through it. What do the row, the column and the number in a cell stand for?
4. Which cell is the first orange one? Which earlier cell had the same parts?
5. If every way is built from its smallest part up, how many ways are there to build 1, 2, 3?
6. So after taking a 2, which sizes are out?
7. Now the other end. If the first of three parts is 3, what is the least the three add up to? Show `even-share`, one row at a time.
8. What is the biggest next part when 5 is left for 2 parts?
9. Show `in-order`, then step through it. For each crossed cell, which limit rules it out?
10. When one part is left to pick, how many sizes does the loop try, and how many work?
11. All the calls share one list. What must a call do before it saves the list, and before it tries its next size?

## Traps

- **Starting again from 1 at every step.** Ask how many times the parts 1, 2, 3 come out. Let them run `example-2`.
- **Starting one higher after each part.** Ask whether a part may repeat. Let them run `two-twos`.
- **Stopping one below the even share.** Ask what the first part must be when 2 is split into 2 parts. Let them run `two-twos`.
- **Keeping the first cap for every part.** Ask how big the last part of 5 can be. Let them run `example-1`.
- **Stopping as soon as nothing is left.** Ask how many parts each list must have. Let them run `count-trap`.
- **Saving the shared list without a copy.** Ask what every saved list holds once the search is over. Let them run `example-1`.

## Prerequisites

- Recursion, and how each call keeps its own amount left.
- A list that grows as a search goes deeper and shrinks as it comes back.
- Division that rounds down.
