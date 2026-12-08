## Check every substring

Fix a start. Walk the end to the right, keeping a set of the letters seen. When the set has exactly `k` letters, count the substring. Once it has more than `k`, stop: longer ends from that start can only add letters. This is correct, but for a string of 100,000 equal letters it still checks about 5 billion substrings: O(n²) time, O(1) space, since the set never holds more than 26 letters.

## Count at most k, then subtract

Counting windows with at most `k` different letters is easy in one pass. Move the right end across the string, add its letter, and while the window has more than `k` letters, move the left end forward. Each right end then adds the window length to the total, because every start from the left end up to the right end gives a window with at most `k` letters.

Do the same count with `k - 1`. Substrings with at most `k - 1` letters are in both totals and cancel out, leaving exactly the ones with `k` letters.

Walkthrough on `aabbc` with `k` equal to 2. With at most 2 letters, the total is 13. With at most 1 letter, the total is 7: the runs `aa`, `bb` and `c` give 3 + 3 + 1 windows. The difference is 6.

Each pass moves both ends forward at most n times: O(n) time, and O(1) space for the 26 letter counts.
