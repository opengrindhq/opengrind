## Compare the letters around each space

A circular sentence has two kinds of link. Each space joins two words, so the letter just before the space must equal the letter just after it. The other link is the wrap-around: the last letter of the sentence must equal the first letter.

So the check has two parts. First compare the first and last characters. Then look at every space and compare the characters on its two sides. If any pair differs, the sentence is not circular. If every check passes, it is.

The sentence has no leading or trailing spaces, so every space has a letter on each side, and the comparisons never run off the ends.

Take `sentence = "pot tap"`. The first and last letters are p and p, so the wrap-around holds. The one space sits between t and t. Both checks pass, so the sentence is circular.

Take `sentence = "moon noon"`. The first and last letters are m and n, so the wrap-around fails at once. The answer is false.

Each character is read once, with a constant amount of extra work. That is O(n) time and O(1) space.
