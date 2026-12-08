# Count the Number of Consistent Strings

A word is good when every one of its letters is allowed. The task is to count the good words.

## Check each letter

For each word, look at each letter and search the allowed letters for it. If a letter is missing, the word is not good. Otherwise count it. A search through the allowed letters takes up to 26 steps, so the total time is O(N * L * A), where N is the number of words, L the longest word and A the number of allowed letters. The space is O(1). With these limits the check is fast enough, so it is a sound answer.

## Compare letter sets as bit masks

Each letter fits in one bit of a 26-bit integer. Set one bit per allowed letter. For each word, build the same kind of integer from its letters. The word is good when its bits sit inside the allowed bits, which is the test `word_bits & ~allowed_bits == 0`. That one operation replaces the search for each letter.

Each word costs time proportional to its own length, so the total time is O(total length of the words), with O(1) extra space.

## Walkthrough

Take allowed = "xyz" and the words "xx", "yzy", "xa" and "zyx". The allowed bits cover x, y and z. The word "xx" has only the x bit, which is inside, so it is good. "yzy" and "zyx" are inside as well. "xa" has an a bit, which is outside, so it is not good. The count is 3.
