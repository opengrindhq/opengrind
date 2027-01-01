## Pattern

Look at one bit at a time: work out what OR does to the last digit, then scan the list once.

## Key insight

OR never removes a 1. So every number we pick must end in 0, which means it is even. Two even numbers are enough.

## Questions that lead there

1. Show `question`. How does OR decide each digit of the result?
2. Which digit of the OR does the question ask about?
3. How would you solve it with no cleverness? Show `every-pair`, then step through it.
4. Why is it enough to try pairs, and not bigger choices?
5. In the pairs that failed, what did the last digits look like?
6. What if we combine the whole list? Show `one-stays`, then step through it. When does the last digit of `total` become 1, and can it go back to 0?
7. So which numbers can never be in our choice?
8. Can we judge each number without looking at the others? Show `count`, then step through it.
9. How many numbers that end in 0 do we need? Show `lone-even`, then step through it.

## Traps

- **Accepting a single even number.** Ask what it would be picked with. Let them run `lone-even-trap`.
- **Combining the whole list.** Ask whether every number has to be picked. Let them run `mixed-evens`.
- **Pairing a number with itself.** Starting the second loop at the first number's own position uses one position twice. Let them run `even-and-odd-pair`.
- **Counting different values.** Putting the numbers in a set loses equal ones. Let them run `example-3`.

## Prerequisites

- Reading a small number in binary.
- What bitwise OR does to two digits.
- A single pass over a list with a counter.
