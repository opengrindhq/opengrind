## Check every substring

A string of 100,000 digits has about 5 billion substrings, and many of them spell enormous numbers. We need the count without reading each one.

Start with the plain way anyway. Pick a start, then grow the substring one digit at a time. We don't need its whole value, only the remainder: what is left over after dividing by 5.

Adding a digit makes the value ten times as big, plus that digit. Whole fives times ten are still whole fives. So the old remainder is enough to work out the new one. The substring 26 leaves 1. Add 0, and `1 × 10 + 0 = 10` leaves 0, so 260 counts.

The picture below does this for every substring of `2605`. Each cell of the grid is one substring, and holds what is left over. Once the grid is full, read down its columns.

<figure data-figure="every-substring"></figure>

It finds all 7, because no substring is skipped. But every start walks to the end of the string. That is O(n²) time and O(1) space, too slow for 100,000 digits.

## Count by ending position

Every column of that grid held one number, repeated. A column is all the substrings that end at the same digit, so the start made no difference. Why?

Split any number into its tens and its last digit. Ten is two fives, so the tens never leave anything over. Only the last digit can. The picture below lays 26 out in rows of five: the tens fill whole rows, and the ones decide what is left.

<figure data-figure="rows-of-five"></figure>

So a number is divisible by 5 exactly when its last digit is 0 or 5. One look at the digit where substrings end settles all of them at once.

If that digit is 0 or 5, every start works: position 0, 1, and so on up to the digit itself. For the digit at position `end`, that is `end + 1` substrings. If it is any other digit, none of them count.

The picture below walks `2605` again. Watch each step settle a whole column, where the first approach filled it cell by cell.

<figure data-figure="count-by-end"></figure>

The 0 adds 3 and the 5 adds 4, which makes 7.

### Why nothing is missed

Every substring ends at exactly one position, so it sits in exactly one column. No substring is counted twice, and none is left out. Leading zeros change nothing, because the rule only reads the last digit.

The easy slip is to add 1 for each 0 or 5. That counts the digit alone and forgets the longer substrings that end there. On `15` it returns 1, but both `15` and `5` count, so the answer is 2.

The other slip is the size of the total. With 100,000 zeros, every substring counts, and the answer is 5,000,050,000. In C++ and Java, keep the total in a 64-bit integer.

### Cost

Each digit is read once, with constant work, so this is O(n) time. Only the total and the position are stored, so it is O(1) space.
