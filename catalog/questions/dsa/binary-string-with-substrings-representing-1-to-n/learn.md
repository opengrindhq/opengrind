## Pattern

Turn the search around: collect what the string holds in a set, then compare its size with what is needed.

## Key insight

Only a piece that starts with a 1, and is no longer than the spelling of `n`, can spell a number from 1 to `n`. Put those numbers in a set. All of 1 to `n` are there exactly when the set holds `n` numbers.

## Questions that lead there

1. Show `question`. Where in s is 2 spelled? Where is 3?
2. How would you check the numbers with no cleverness at all? Show `search-each`, then step through it.
3. What if `n` is a billion and s has 1,000 characters? Can that search run a billion times?
4. What does every one of those searches read again?
5. Turn it around: which pieces of s can spell a number at all? What about one that starts with 0?
6. How long can a useful piece be, if 4 is the biggest number? Show `which-pieces`, then step through it.
7. You have read 10 as 2. The next character is 0. What is 100, without starting over?
8. The same number may be spelled in two places. How do we count it once? Show `collect`, then step through it.
9. The set holds only numbers from 1 to `n`. What does its size tell you?

## Traps

- **Counting pieces, not different numbers.** Show the count-trap picture and step through it. Let them run `trap-repeats`.
- **Reading pieces that start with 0.** The number 0 gets into the set and the count is one too high. Let them run `lone-zero`, then `two-chars`.
- **Stopping one character too soon.** Ask how many characters 4 has in binary. Let them run `example-4`.
- **Going through every number up to n without stopping.** With n at a billion it never finishes in time. Let them run `ones-run-huge`.

## Prerequisites

- Reading a binary number, and what adding a bit on the right does to it.
- Sets, and why a set holds one copy of each value.
- Loops over every start and end of a piece of a string.
