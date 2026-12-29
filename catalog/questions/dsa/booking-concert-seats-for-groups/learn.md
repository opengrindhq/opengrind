## Pattern

A segment tree over the rows, where each node keeps the longest run and the total of its rows.

## Key insight

A row's free seats are always one run at its right end, so one number describes a row. If the longest run in a block of rows is shorter than the group, one look skips the whole block.

## Questions that lead there

1. Show `question`. How do the two kinds of party differ in what they accept?
2. A row may have a billion seats. After a few bookings, where are its free seats? Can they be in two separate pieces?
3. So what is the least you need to remember about one row? Show `each-row`, then step through it.
4. How many rows might one call read? With 50,000 rows and 50,000 calls, how many looks is that?
5. Take a block of rows. Which single number about it would let a group of 4 skip them all?
6. And which number about a block would help a scatter?
7. Now halve the rows into blocks, and halve those again. When one row loses seats, which blocks change? Show `save`, then step through it.
8. How does a gather find the lowest row that fits, starting from the top? Show `walk`, then step through it.
9. In the second search of `walk`, row 3 is empty. Why is the answer still an empty list?
10. A scatter accepts rows 0 to 2. Which blocks cover those rows exactly once? Show `count`, then step through it.
11. One scatter can fill thousands of rows. Why is that not a problem over all the calls?

## Traps

- **Leaving out the highest row.** Ask: "Is the row numbered max_row accepted?" Let them run `row-limit-inclusive`.
- **Using the total to answer a gather.** Ask whether 4 free seats in two rows can seat 4 people side by side. Let them run `example-4`.
- **Booking before counting in a scatter.** Ask what happens to the seats when the party turns out not to fit. Let them run `example-4`.
- **Searching the whole hall in a gather.** A row past the highest accepted one may fit. Ask who said it was allowed. Let them run `example-4`.
- **Starting every scatter at row 0.** The answers are right, but full rows are read again each time. Ask whether a full row can ever open up. Let them time `large-scatter-heavy`.
- **Keeping totals in 32 bits.** The whole hall can hold 50 trillion seats. In C++ or Java, let them run `large-mixed`.

## Prerequisites

- Classes that keep state between calls.
- Trees and simple recursion.
- What a logarithm means: how often you can halve a number.
