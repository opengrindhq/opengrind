## Give each letter a row

Write down which row each letter sits on, once, in a table. Lower-case the letters first, so `Q` and `q` share an entry. Then a word is typed on one row exactly when all of its letters have the same row number.

For each word, collect the set of row numbers its letters give. If the set has one number, keep the word. Otherwise, drop it. Words are kept in their original order.

Take the first example, `Quiet`, `Pour`, `rapid`. For `Quiet`, every letter lowercases to a top-row letter, so the set is `{0}` and the word is kept. For `rapid`, the letters give row 0 for `r` and row 1 for `a`, so the set is `{0, 1}` and the word is dropped.

Time is linear in the total number of letters. The table has 26 entries, so the extra space is constant. With at most 20 words of 100 letters, this is quick.

Checking each letter against the three rows as strings would also work, and it is fine at this size. The table is simpler to read once it is built.
