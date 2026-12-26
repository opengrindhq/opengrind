## Pattern

Build the candidates instead of searching for them. When only numbers of one shape can be the answer, list those in order and test each one.

## Key insight

A palindrome is fixed by its half: the digits up to and including the middle one. Counting through the halves gives every palindrome of a length in order. An even number of digits can be skipped, because 11 divides every such palindrome. Only 11 itself is prime.

## Questions that lead there

1. Show `question`. Which column has a yes for prime, and which has one for palindrome? What are we looking for?
2. How would you find the answer with no cleverness at all? How many divisions does one prime near 100,000,000 take?
3. Of all the numbers that walk tests, which ones could never be the answer?
4. Divide 1221, 3443 and 123321 by 11. What do you notice?
5. Show `elevens` and step to the inner pair. What is each pair worth? Why must their sum be a multiple of 11?
6. Step on to the wider pair. Why does the same hold for six digits, and for eight? Which one multiple of 11 do we keep?
7. In a palindrome with five digits, which digits can you choose, and which are copies?
8. Show `build`, then step through it. When the half goes up by one, can the palindrome go down? Could one be missed in between?
9. At the third row, what would happen if the test stopped just before the square root?
10. The loop starts at the smallest half. For n = 12300, what must it do with the palindromes below n?
11. Show `fewer` and step through it. How many prime tests are left?

## Traps

- **Forgetting 11.** Ask: "Is 11 a palindrome? Is it prime?" Let them run `ten-to-eleven`.
- **Forgetting that 2 is prime.** Ask: "Does a rule about even numbers hold for 2?" Let them run `two-is-prime`.
- **Counting 1 as a prime.** Ask: "Is 1 greater than 1?" Let them run `from-one`.
- **Returning a palindrome below n.** Ask: "Where does the loop start, and is that number large enough?" Let them run `example-3`.
- **Stopping before the square root.** Ask: "What is 101 times 101?" Let them run `example-2`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- Reading a number's digits as text, and reversing them.
- Testing a prime by dividing up to its square root.
