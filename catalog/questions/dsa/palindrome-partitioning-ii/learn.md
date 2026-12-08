## Pattern

Answers for prefixes. Each best answer is built from smaller best answers, and the palindromes that end at a letter say how to extend them.

## Key insight

Keep the fewest cuts for every prefix. The last piece of a prefix is a palindrome that ends at its last letter. If that piece starts at letter `l`, the cuts before it are the fewest for the prefix before `l`, and the piece adds one more.

## Questions that lead there

1. How many ways are there to place cuts in a string of 2000 letters? Could you check them all?
2. If you cut a string into a first piece and a rest, does the rest need its own best answer?
3. Which earlier answers do you need for the prefix that ends at letter `r`?
4. Where can a palindrome that ends at `r` start? How would you find them without checking every start?
5. Could a palindrome be found by growing outward from its middle?
6. When you find a palindrome from `l` to `r`, which stored answer does it improve, and what do you add to it?

## Traps

- **Taking the longest piece first.** Ask what the rest of the string needs after that piece. Let them run `greedy-trap`.
- **Forgetting the piece that starts at the front.** Ask how many cuts a palindrome needs when nothing comes before it. Let them run `two-same`.
- **Counting pieces instead of cuts.** Ask what the answer is for a string that is already a palindrome. Let them run `example-1` by hand, then `one-letter`.

## Prerequisites

- Palindromes and how to check one.
- Dynamic programming over prefixes, with a table of the best value for each prefix.
- Why a smaller prefix is solved before a larger one.
