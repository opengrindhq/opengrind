You are given a binary string `s`, made only of the characters `0` and `1`. Number its characters from 0. Positions 0 and 1 form one pair, positions 2 and 3 form the next pair, and so on, so every pair starts at an even position.

You may swap the two characters inside any pair, as many times as you like. Each pair is swapped on its own, and a swap in one pair does not change any other pair.

After you choose the swaps, look at the resulting string. Find a contiguous part of it in which every character is at least as large as the one before it. Choose the swaps so that this part is as long as possible, and return its length.

## Constraints

- `2 <= len(s) <= 200000`
- `len(s)` is even
- `s` contains only the characters `0` and `1`
