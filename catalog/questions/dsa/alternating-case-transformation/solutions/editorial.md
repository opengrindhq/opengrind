## Count back from every character

Changing the case of one letter is easy. The hard part is knowing which case it should get, because digits, spaces and symbols sit between the letters.

Only the letters before it matter. With an even number of letters before it, a letter is the first, third or fifth one, so it is lowercase. With an odd number, it is uppercase.

The direct way is to count them each time. For each character, look back over everything before it and count the letters. A character that is not a letter is copied as it is.

The picture below runs this on `Ab-Cd9`. Watch the grid: each filled cell is one look back at an earlier character.

<figure data-figure="look-back"></figure>

The answer is correct, but the rows repeat each other. Every row looks at all the characters of the row above, plus one more.

For `n` characters that is `0 + 1 + 2 + … + (n - 1)` looks, which is O(n²) time. At 100,000 characters it is about 5 billion looks, which is too slow. The result takes O(n) space.

## Count letters as you go

Moving one character to the right changes the count by at most one. It grows by 1 if we just passed a letter, and stays the same if we didn't. So there is no need to look back. Keep one count, and raise it after each letter.

The picture below runs this on the same string. The middle row is the count each character receives. Watch the dash: the count is the same before and after it.

<figure data-figure="carry-count"></figure>

This is a single pass with a counter. Only odd or even matters, so a true/false flag that flips after each letter works just as well.

### Why it's correct

The count starts at 0, and no letter comes before the first character. After that it grows exactly when a letter is passed. So at every character it equals the number of letters before it, which is what the slow version counted. The same rule then gives the same case.

### The trap: using the position

It is tempting to use the character's position and skip the count. That works until something other than a letter appears. The picture below shows it going wrong.

<figure data-figure="by-position"></figure>

The smallest test that catches this is `xx9x`. Position 3 is odd, so the last letter comes out as `X`. But it has two letters before it, so it should be `x`.

A second slip is to change only the letters that should be uppercase and copy the others. On `ZZZZ` that returns `ZZZZ`, not `zZzZ`. Each letter must be set to its case, whatever case it had.

### Cost

Each character is read once, with constant work, so this is O(n) time. The result has as many characters as the string, so it takes O(n) space. Apart from the result, only the count is stored.
