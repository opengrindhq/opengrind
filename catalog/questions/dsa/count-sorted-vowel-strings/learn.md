## Pattern

Count the valid strings by their last letter, one letter longer at a time.

## Key insight

A string can only grow by a letter at or after its last one. So the number of strings ending in a given vowel, at the next length, is the total of the counts up to that vowel. Five running counts are enough, however long the string is.

## Questions that lead there

1. Write out the strings of length 2 by hand. How many begin with each vowel?
2. Which strings of length 3 end in `o`? Which strings of length 2 can they grow from?
3. Do you need to remember every string, or only how many end in each vowel?
4. If you use a formula, can you compute it with whole numbers only? What goes wrong with floating-point numbers?
5. How many numbers do you update for each extra letter?

## Traps

- **Computing the formula with floats.** Ask: is the float you got exactly a whole number, or only close to one? Let them run `six-letters`.

## Prerequisites

- Counting by cases, and running totals.
- The idea of a count that depends only on the last letter.
