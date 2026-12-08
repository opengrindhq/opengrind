## Pattern

Choose one edge in the string, and count the cost of each side of it. Then notice that the best cost can be carried forward one character at a time.

## Key insight

Every final string is a block of 0s and then a block of 1s. Each 0 can either be flipped to a 1, which is one more flip on top of the best so far, or it can stay, which forces every earlier 1 to flip to 0 and costs the count of 1s. The best so far and the count of 1s are enough to decide each character.

## Questions that lead there

1. Write the finished string down for a few edge positions. What does each side have to look like?
2. For one edge, which characters are wrong on the left, and which are wrong on the right?
3. Try every edge on a long string. How much work is that?
4. Walk the string once. What do you need to remember about the 1s you have passed?
5. When you meet a 0, which two costs can you pay, and which one is cheaper?

## Traps

- **Only all-0 or all-1.** A split in the middle can beat both extremes. Let them run `alternating-short`.
- **Only flipping 0s.** Flipping the earlier 1s can be cheaper. Let them run `one-zero-then-ones`.
- **Forgetting the empty block.** The edge can sit at the very start or the very end. Let them run `one-char-one`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running count and a running minimum.
- Counting the characters on each side of a split point.
