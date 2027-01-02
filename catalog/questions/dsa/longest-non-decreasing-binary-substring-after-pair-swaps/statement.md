You are given a binary string `s`, made only of the characters `0` and `1`. Positions are numbered from 0. Positions 0 and 1 form one pair, positions 2 and 3 form the next, and so on.

<figure data-figure="question"></figure>

In each pair, you may swap the two characters or leave them as they are. Every pair is decided on its own. Characters never move from one pair to another.

After the swaps, look for a run: a contiguous part of the string in which no character is smaller than the one before it. So a run is some `0`s, then some `1`s, and either part may be missing. It may start or end in the middle of a pair.

Choose the swaps that make the longest run as long as possible, and return its length.

## Constraints

- `2 <= len(s) <= 200000`
- `len(s)` is even
- `s` contains only the characters `0` and `1`
