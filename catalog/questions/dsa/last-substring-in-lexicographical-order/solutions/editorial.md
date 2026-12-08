## Compare every substring

There are about n squared over two substrings, and comparing two of them can take n letters. Checking every one is correct, but it is O(n³) time for 400,000 letters, which is hopeless. Only tiny strings finish.

## Keep the best tail

Any substring is no bigger than the tail that starts at the same place, because the tail has the substring as its prefix and is at least as long. So the answer is always a tail. Walk the starts from left to right and keep the tail that sorts last so far. That is about n comparisons, each up to n letters: O(n²) time.

## Race two starts

Keep a best start `i` and a challenger `j`, and a count `k` of how many letters from them have matched. Move both forward together while the letters match.

At the first mismatch the smaller letter loses. If the challenger wins, every start from `i` up to `i + k` is beaten, so jump `i` past them. If the best start wins, every start from `j` up to `j + k` is beaten, so jump `j` past them. If the two pointers meet, move the challenger one step on.

Take `s = "dcbdcd"`: starts 0 and 1 mismatch at once, `d` beats `c`, so the challenger 1 is dropped and j moves to 2. Starts 0 and 2 mismatch with `d` against `b`, so start 2 is dropped and j moves to 3. Starts 0 and 3 match for `dc`, then `d` beats `b`, so start 0 is dropped and i moves to 3. The answer is `dcd`.

A step either extends the match or moves a pointer past the whole matched run, and the pointers never go back, so the total work is O(n) time and O(n) space for the string.
