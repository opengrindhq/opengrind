## Check each starting index

A word is in the text exactly when some starting position in the text holds all of its letters in order. So each word can be answered on its own: look at every position where it could begin, compare the letters, and stop as soon as one matches.

Take `s = "Hello big world"` and the word `big`. The text has 15 characters and the word has 3, so there are 13 starting positions to check, from 0 to 12. Position 0 gives `Hel`, and nothing matches until position 6, where the letters are `big`. The word is found, so its answer is true.

Now the word `Big`. It has the same letters but a capital B. All 13 positions are compared, and none matches, so the answer is false. Case matters, so the comparison is exact.

Cost: a word of length m is compared at up to |S| starting positions, and each comparison takes up to m letter checks. With N words that is O(N * |S| * |W|) time, and O(1) extra space beyond the answer list. At the limits, 1000 words, a text of 1000 characters and words of 10 letters, that is about 10 million letter comparisons. That is well within the limit, so no faster method is needed here. A language with a built-in substring search can use it for the same result.
