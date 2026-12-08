## Try every split with no saved answers

From the start of the string, there are two choices. Leave the first letter over, and carry on from the next letter. Or take a dictionary word that starts here and carry on from the letter after it. Try both, at every position, and keep the fewest leftover letters. This is correct, and with 50 letters it is easy to check on small cases. But the same suffix of the string gets worked out again and again, and the number of ways to split a 50-letter string grows exponentially, so the time is O(2ⁿ) in the worst case. Space is O(n) for the recursion.

## Keep the best answer for each prefix

Let `fewest[i]` be the fewest leftover letters in the first `i` letters of `s`. The empty prefix has `fewest[0] = 0`.

For each prefix of length `i`, there are two ways to get its answer. The last letter can be left over, which gives `fewest[i - 1] + 1`. Or a dictionary word can end exactly at position `i`. If the word starts at `start`, it covers `s[start:i]`, and the answer is `fewest[start]`. Take the smallest of these.

Walkthrough on `s = "hellothere"` with the words `hello` and `the`. The first five prefixes give `fewest` values 1, 2, 3, 4, 0, because `hello` ends at position 5 and covers everything before it. The prefix of length 6 has no word ending there, so it gets `fewest[5] + 1 = 1`. The prefix of length 8 ends with `the`, starting at position 5, so it gets `fewest[5] = 0`. The prefix of length 9 gets 1, and the full string gets 2.

Time is O(n³) as written: there are O(n²) pairs of start and end, and each is checked with a substring lookup that costs up to n. For 50 letters that is at most about 125,000 letter comparisons. Only trying ends within the longest word's length would cut this down. Space is O(n).
