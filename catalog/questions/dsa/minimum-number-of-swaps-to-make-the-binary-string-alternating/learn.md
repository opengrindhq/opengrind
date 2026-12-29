## Pattern

Compare the input with each of the few results that are allowed. Then pair up the errors, because one move can fix two.

## Key insight

A swap that joins a misplaced one with a misplaced zero puts both in place. A form that swaps can reach has as many ones as `s`, so the two kinds are equal in number. The count of misplaced ones is the number of swaps.

## Questions that lead there

1. Show `question`. If the finished string starts with 0, what must the second character be? And the third?
2. So how many different finished strings are there for a given length?
3. Pick one of them. Which ones of `s` stand in the wrong place? Which zeros?
4. How many characters can one swap put in place at best? Which two would you choose?
5. Show `make-swaps`, then step through it. Why are there always as many purple cells as orange ones?
6. Do you need to make the swaps to know how many there are? Show `count-ones`, then step through it.
7. Can a swap change how many ones the string holds? What does that say about which forms you can reach?
8. How many ones does each form hold when the length is odd? Show `odd-length`, then step through it.
9. What if neither form has the right number? Show `no-form`.
10. Could any other order of swaps use fewer? By how much can one swap lower the number of misplaced ones?

## Traps

- **Trying only the form that starts with 0.** That gives 2 on `alternating-one-start`, where the answer is 0. Ask whether the finished string has to start with 0.
- **Counting every mismatch.** That gives 2 on `example-1`, where the answer is 1. Ask how many mismatches one swap can fix.
- **Not checking the number of ones.** That gives 0 on `example-2`, where the answer is -1. Ask how many ones each form needs.
- **Returning -1 whenever the zeros and ones differ in number.** That gives -1 on `example-3`, where the answer is 1. Ask how many ones an alternating string of five characters holds.

## Prerequisites

- Reading a string by position.
- Telling even positions from odd ones with the remainder.
- Saying why a number of moves is the fewest, at least informally.
