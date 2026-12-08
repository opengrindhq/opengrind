## Share out each letter evenly

Moves never create or destroy a letter. They only carry letters from one word to another. So the number of each letter across all the words stays the same.

If the words end up identical, say each word is `W`, then every word holds the same copies of each letter. For a letter that appears `c` times in total, every word gets `c / n` copies, where `n` is the number of words. So `c` must divide evenly by `n`.

The reverse also holds. When every letter's total divides evenly, you can move letters until each word has its share. So the answer is `true` exactly when every letter's total is a multiple of `n`.

Take `words = ["hi", "ih", "h"]`, so `n = 3`. The totals are `h = 3` and `i = 2`. The total for `h` splits into three shares of one. The total for `i` does not split evenly, so the answer is `false`.

Counting the letters takes one pass over all the words, and the check looks at 26 totals. That is O(L) time for L letters in all, and O(26) space.

Checking the total length alone is not enough: the total can split evenly while one letter does not.
