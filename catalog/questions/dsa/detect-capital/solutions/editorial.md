## Count the capitals

The three accepted shapes depend on two facts: how many capital letters the word has, and where they sit. So count the capitals first.

- If the count is zero, every letter is lower case. Accept.
- If the count equals the length of the word, every letter is a capital. Accept.
- If the count is one, accept only when that capital is the first letter.
- Any other count is a mixed word that does not fit a shape. Reject.

Take the word `tOKYO`. It has five letters, and four of them are capitals: O, K, Y and O. The count is neither zero, nor five, nor one. So the answer is false. The first letter is lower case, which is what rules out the shape with one capital at the front.

The walk reads each letter once and does constant work at each, so the time is O(n). The only extra memory is the count, so the space is O(1).
