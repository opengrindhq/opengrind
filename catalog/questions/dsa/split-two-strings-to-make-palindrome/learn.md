## Pattern

Two pointers from opposite ends, one in each string. They stop at the first pair that differs, and then two middles are read. The same steps run again with the strings swapped.

## Key insight

Only the first pair that differs matters. No working cut can use both of its letters. So the middle comes whole from one string, and there are only two middles to read.

## Questions that lead there

1. Show `question`. This cut gives two joins. Is either one a palindrome? What would another cut give?
2. How would you answer this with no cleverness at all? How many letters does that read for strings of 100,000?
3. Take the left piece from a and the right piece from b. Which two letters must match first? Show `two-cuts-left` up to the two words.
4. Now see every cut as a row. Which rows contain both red letters? Can any of them work? Show the cuts that use both letters.
5. Look at row 0 and row 1. What is the same in them? Which one has ends that surely match? Show the cuts with a repeated middle.
6. So how many rows are left to read, and which string does each middle come from? Show the two cuts left.
7. Show `one-order`, then step through it. Why is it enough to read only the middle of a row?
8. What if no pair ever differs?
9. Every join so far started with a. What is still untested? Show `both-orders`, then step through it.

## Traps

- **Trying only one order.** Ask: "Can the left piece come from b?" Let them run `one-way-trap`.
- **Returning false at the first pair that differs.** Ask: "Could the middle come whole from one string?" Let them run `example-4`.
- **Reading the middle of only the string that gives the left piece.** Ask: "Which cut takes the whole middle from the other string?" Let them run `example-4`.
- **Starting the middle check one place too far in.** The pair that differs is part of the middle, because both its places now come from one string. Let them run `no-match`.

## Prerequisites

- Reading a letter of a string by its position.
- Checking a palindrome by comparing letters from both ends.
