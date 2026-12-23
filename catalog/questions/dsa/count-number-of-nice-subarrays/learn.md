## Pattern

A running count of odd numbers from the front of the list, and a table of how many times each count has come up.

## Key insight

The number of odd numbers in a piece is the running count at its end minus the running count just before its start. So the nice pieces that end here are counted by one question: how many times did the current count minus `k` come up before?

## Questions that lead there

1. Show `question`. Can you find a piece that holds exactly 2 odd numbers? Is there another with the same end?
2. How would you count them all with no cleverness? Show `every-piece`, then step through it.
3. Why is it safe to stop a row once its count goes above `k`?
4. When does stopping early not help, and how many pieces is that for 50,000 numbers?
5. Keep one odd count from the front of 8, 5, 7, 6. What is it after each number?
6. The count at the end is 2, and before the 7 it was 1. How many odd numbers does the piece 7, 6 hold?
7. So if the count now is 1 and `k` is 1, what must the count have been before a nice piece?
8. How could you know how many times that count came up, without looking back? Show `running-odds`, then step through it.
9. At the 5, one look finds two pieces. Which two, and what do they have in common?
10. Why does the table start with count 0 seen once?

## Traps

- **Counting pieces with too many odd numbers.** Ask: "Is a piece with two odd numbers nice when k is 1?" Let them run `one-odd-trap`.
- **Leaving out the empty start.** Ask: "What was the count before the first number, and where is it recorded?" Let them run `prefix-trap`.
- **Finding only one start for each end.** Ask what happens to the odd count when an even number at the front of a piece is dropped. Then show the running count picture at the 5, and let them run `example-4`.
- **Looking up a count below 0.** Ask what the table should answer when fewer than k odd numbers have been read. Let them run `one-even`: Java and JavaScript fail there, while Python or C++ may pass by luck.

## Prerequisites

- Arrays and a single pass over them.
- Telling odd from even with the remainder after dividing by two.
- Counting how often each value comes up, in an array or a hash map.
