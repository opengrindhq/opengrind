## Look for each letter

For every letter from `a` to `z`, search the sentence for it. If any letter is missing, the answer is no. Each search reads the sentence once, so there are 26 passes: O(26 · n) time, O(1) space. The count of 26 is fixed, so this is linear in practice. It is a simple first answer.

## Collect the letters seen

Keep a set of the letters seen so far. Read each character and add it to the set. At the end, the answer is yes when the set holds all 26 letters, and no otherwise. The set can never hold more than 26 letters, so the extra space is O(1). The time is O(n).

On the second example, `abcdefghijklmnopqrstuvwxy`, the set grows by one letter for each new character. After the last `y` it holds 25 letters. The text has ended, and 25 is not 26, so the answer is no.

Reading the text once and noting each letter is the whole method. The count of letters in the set is the only thing that decides the answer.
