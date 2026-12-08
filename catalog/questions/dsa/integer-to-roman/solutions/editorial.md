## Walk a table of values from largest to smallest

Put the values in a list from 1000 down to 1, each with its symbol. The list has the seven basic symbols and the six subtractive pairs: CM, CD, XC, XL, IX and IV. Go down the list. While the number is at least a value, append its symbol and subtract the value. Move on to the next entry when the number is smaller.

This works because the numeral is written from the largest value down, and each pair stands inside one decimal place. Taking the largest value that still fits never puts the wrong symbols in front.

The list has 13 entries, and a numeral is at most 15 symbols long, so the time is O(1). The space is O(1) too.

Take 27 as an example. The value 10 fits twice, leaving 7. The value 9 is too big for 7, so the next fit is 5, which fits once, leaving 2. The value 1 fits twice.

| Value | Symbol added | Left after |
|---|---|---|
| 10 | X | 17 |
| 10 | X | 7 |
| 5 | V | 2 |
| 1 | I | 1 |
| 1 | I | 0 |

Joining the symbols gives XXVII.
