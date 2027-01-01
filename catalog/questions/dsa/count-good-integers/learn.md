## Pattern

Build the palindromes from their first halves, group them by digit set, and count each set's orders with factorials.

## Key insight

Whether a number is good depends only on its digits, not their order. So each digit set adds all of its orders that don't start with 0, once, and a formula counts them without listing them.

## Questions that lead there

1. Show `question`. Why is 990 good, and why isn't 121?
2. How many orders might you try for one ten-digit number? Could you start from the palindromes instead?
3. You know that a four-digit palindrome starts with 18. What is the rest? So how many four-digit palindromes are there?
4. You have a palindrome divisible by k. Which other numbers does it make good? Show `every-order`, then step through it.
5. Stop at 5445. Why did that row add nothing? What do 4554 and 5445 share?
6. So what could you write down for each palindrome, to spot a repeat before doing any work?
7. Take the digits 0, 0, 9, 9. How many orders would four different digits have? What happens when the two 0s trade places?
8. How many of those orders start with 0? Put one 0 in front and count what the others can do.
9. Show `digit-sets`, then step through it. At each new set, ask for the count before the sentence gives it.

## Traps

- **Counting orders that start with 0.** Ask whether 011 has three digits. Let them run `zero-digit-trap`.
- **Counting the same digits twice.** Ask which digits 1881 and 8118 use. Let them run `four-by-nine`.
- **Writing the middle digit twice.** With an odd `n`, the first half includes the middle digit, which has no mirror. Let them run `example-2`: building `1771` in place of `171` changes the answer.

## Prerequisites

- Sets, maps and sorting the characters of a string.
- Factorials, and why `n` different things have `n!` orders.
- The remainder of a division.
