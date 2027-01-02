## Pattern

Build the answer directly: turn a position in an ordered list into the item at that position, without walking the list.

## Key insight

A palindrome is fixed by its first half, and the first halves of one length count up by one with no gaps. So the k-th palindrome comes from the smallest half plus k - 1, copied back.

## Questions that lead there

1. Show `question`. For two digits, which palindrome is number 1, and which is number 9? Is there a number 10?
2. With 5 digits, how many of them can you choose freely before the rest are forced?
3. If one first half is larger than another, which palindrome is larger? Why?
4. So how could you list the palindromes in order, and nothing else? Show `walk`, then step through it.
5. How long does that take with 15 digits and 50,000 queries?
6. Look at the first halves in the walk. What changes from one to the next? Could you name the 900th one without walking?
7. You have the half 103 and need 5 digits. What goes after it? Show `copy-back`, then step through it.
8. Which digit must not be copied when the length is odd?
9. How many first halves are there for a given length? What should a query past that return? Show `run-out`, then step through it.

## Traps

- **Copying the whole half for an odd length.** Ask how many middle digits a 3-digit palindrome has. Let them run `odd-length-first`.
- **Adding k instead of k - 1.** Ask which half the first palindrome uses. Let them run `single-digit-first`.
- **No check against the count.** Ask what half comes after 9. Let them run `single-digits-run-out`.
- **Counting 10 to the power h halves.** Ask whether the first digit can be 0. Let them run `four-digits-run-out`.
- **Dropping the middle digit for an even length too.** Ask how many digits the result has. Let them run `example-1`.

## Prerequisites

- Turning a number into its digits and back.
- Counting how many numbers have a given number of digits.
