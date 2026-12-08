## Try every word at the front

Start at position 0. For each word that matches there, move past it and check the rest the same way. If any route reaches the end of the string, the answer is true. This is correct, but it can take exponential time. A string of many a's, with the words a and aa, makes the search explore every way of cutting it. It is too slow on the largest tests.

## Remember each start position

The answer for a tail of the string never changes, so save it by its start position. Each start position is then worked out once. There are at most 300 start positions and up to 1000 words, and a comparison reads at most 20 letters. The time is O(n * m * L), where m is the number of words and L is the longest word. This is fast enough at these sizes.

## Mark the prefixes that can be cut

Let can[i] say whether the first i letters can be cut into words. can[0] is true, because nothing needs cutting. For each end position i, try each length from 1 up to the longest word. If can[i - length] is true and the piece in between is a word, then can[i] is true. The words sit in a set, so each piece check is quick.

Take the string pineapple with the words pine, apple and pen. can[4] is true, because pine matches from position 0 and can[0] is true. can[9] is true, because apple is the piece from position 4 to 9 and can[4] is true. So the answer is true.

The time is O(n * L^2 + W), where W is the total number of letters in the list. Each end position looks back at most L letters, and each piece is hashed in O(L). The table takes O(n) space, plus O(W) for the set.
