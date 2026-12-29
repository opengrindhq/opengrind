## Pattern

Add up many moves into one total, then do the work once.

## Key insight

A move never changes which letter follows which, going round the word. It only changes where the first letter stands. One signed total gives that place, and full turns can be taken off it.

## Questions that lead there

1. Show `question`. Make the first move by hand. Which letter comes back in at the other end?
2. How would you make one right move by 2 with a single cut?
3. What does a move of exactly `n` places do to a word of `n` letters?
4. Show `each-move`, then step through it. How many letters does each move write again?
5. How many is that for 100,000 letters and 100,000 moves?
6. On every line of `each-move`, start at the blue letter and read round. What stays the same?
7. So what is the least you must remember while reading the moves? Show `one-total`, then step through it.
8. The total has gone below zero. What does that mean? Which column is it in?
9. Which right move, from 0 to `n - 1`, leaves the same word as that total? Show `one-cut`, then step through it.
10. Where is the cut when that number is 0? What does the word become?

## Traps

- **A remainder that keeps its minus sign.** Ask what `-1 % 2` gives in their language. Let them run `two-letters-left`.
- **Left and right mixed up.** Ask which direction sends the last letter to the front. Let them run `example-1`.
- **Full turns left on the total.** Ask where the cut lands when the total is a billion. Let them run `big-right-shift`.
- **A 32-bit total in C++ or Java.** Ask how large the total can get. Let them run `max-total`.

## Prerequisites

- Taking a part of a string from one place to another.
- The remainder after a division.
