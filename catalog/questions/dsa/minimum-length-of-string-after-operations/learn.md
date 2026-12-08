## Pattern

Each letter is its own small problem. Look at how many copies of each letter there are, and what a move can do to that count.

## Key insight

A move removes two copies of one letter and needs three to start. So a letter with an odd count ends with one copy, and one with an even count ends with two. Only the parity of each count matters.

## Questions that lead there

1. What does one move do to the count of the letter it is built on?
2. How many copies does a move need to exist at all?
3. If a letter starts with five copies, what can its count become, and where does it stop?
4. Does one letter's moves change another letter's count?
5. So what is left after every letter has been reduced as far as it goes?

## Traps

- **Keeping two of every repeated letter.** Ask what happens to three copies after one move. Let them run `three-same`.
- **Assuming one copy per letter always remains.** Ask whether four copies can be cut down to one. Let them run `four-same`.
- **Simulating without a stop.** Ask how many moves a long string allows. Let them run `alphabet-repeats`.

## Prerequisites

- Counting occurrences with a map or an array of 26.
- Parity: odd and even.
- Thinking about what an operation removes, and what it needs in place.
