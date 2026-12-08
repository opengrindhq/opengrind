Write a number out as its digits, the way you would read it aloud. A piece is a run of k digits that sit next to each other in that digit string. Read each piece as a number. Leading zeros are allowed in a piece, so the piece 05 is the number 5.

Count the pieces that are not zero and that divide num evenly, with nothing left over.

Return that count.

## Constraints

- `1 <= num <= 10^9`
- `1 <= k <= the number of digits in num`
