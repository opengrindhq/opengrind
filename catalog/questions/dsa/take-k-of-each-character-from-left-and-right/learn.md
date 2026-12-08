## Pattern

Flip "take from both ends" into "leave one middle block", then find the widest block that leaves enough behind.

## Key insight

Characters taken from the two ends are everything outside one contiguous middle block. If a letter appears `t` times overall and `c` times inside the block, you collect `t - c` of it, so the block may hold at most `t - k`. The fewest moves is the shortest outside, which is the string length minus the widest such block.

## Questions that lead there

1. What do the characters you do not take look like in the string?
2. If the middle block holds many copies of a letter, how many did you collect?
3. How long may the middle block be for a given letter?
4. Which block do you want to find, and how can its counts be kept current as you move?
5. How do you know at the start that the answer is possible at all?

## Traps

- **Grabbing a needed end whenever one is available.** `greedy-trap` shows a walk that stops with a letter still missing.
- **Using only one end.** `one-side-trap` needs a few characters from each side, so a prefix-only or suffix-only answer is too long.
- **Forgetting that k can be zero.** `k-zero-six` expects 0 minutes, which a version that always takes something gets wrong.

## Prerequisites

- Counting the letters of a string.
- Moving two indices forward over a string without ever moving them back.
