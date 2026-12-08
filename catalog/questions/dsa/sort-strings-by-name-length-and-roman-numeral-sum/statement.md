Each string in `entries` is a name, then one space, then a Roman numeral, such as `Ivy IX`. Give every string a score: the number of letters in its name plus the value of its numeral.

Return the strings sorted by score, smallest first. Strings with equal scores keep the order they had in `entries`.

Roman numerals use I = 1, V = 5, X = 10, L = 50, C = 100, D = 500 and M = 1000. When a smaller letter comes before a larger one, it is subtracted: IV is 4, IX is 9, XL is 40, XC is 90, CD is 400 and CM is 900. Otherwise the letters are added, so VIII is 8 and XII is 12.

## Constraints

- `1 <= entries.length <= 10^5`
- Each name is 1 to 20 English letters, upper or lower case.
- Each numeral is the usual form of a whole number from 1 to 3999.
- Names may repeat.
