## Count letters in every substring

Take each starting position and extend the substring one letter at a time. Keep a count of each letter in the substring, and track how many letters have a count of exactly one. Add that number after each extension. Every substring is visited once, so the total is exact.

It is simple, but a string of 100,000 letters has about 5 billion substrings, so this is O(n²) time with O(1) extra space. It is the right starting point, and the next step makes it linear.

## Count each position's share

Look at one occurrence of a letter at position `i`. Let `p1` be the position of the previous copy of the same letter, or -1 if there is none. Let `n1` be the position of the next copy, or the end of the string. The letter at `i` is unique in exactly the substrings that start after `p1` and end before `n1`. That gives `(i - p1) × (n1 - i)` substrings. Add that up for every position, and you have the answer.

Now sweep left to right, keeping the last two positions of each letter. Let `running` be the sum of unique counts over all substrings that end at the current position. Moving to position `i` with letter `c`, two things happen. The letter at `i` becomes unique in the substrings that start after `p1`, which adds `i - p1` to the count. And the copy at `p1` stops being unique in the substrings that start at or before `p1` but after `p2`, the copy before it, which takes away `p1 - p2`. So `running` changes by `(i - p1) - (p1 - p2)`, and the total grows by `running`.

Work through `CAC`. At position 0, `running` is 1. At position 1, `A` is new, so `running` becomes 3, and the total is 4. At position 2, the `C` has its previous copy at 0 and none before it, so `running` changes by `2 - 1 = 1` and becomes 4. The total is 8.

Time is O(n) and space is O(1) for the 26 letters.
