## Pattern

Prefix sums with a parity check: a running left sum gives every difference, and then the total alone turns out to decide them all.

## Key insight

The difference is the total with the right sum taken off twice. Taking the same number off twice never turns even into odd. So every cut's difference is even when the total is even, and odd when it is odd.

## Questions that lead there

1. Show `question`. Where can you cut this list, and why is there no cut after the last number?
2. How would you test one cut? Which two sums do you need?
3. When the cut moves one place, which number changes sides? If you know the total, how do you find the right sum?
4. Show `every-cut`, then step through it. What do you notice about the last column?
5. When 3 crosses over, by how much does the difference change? Why is that change always even?
6. Show `flip-signs` at its start. What does a minus sign mean in a row?
7. Step through it. The total adds the right part and the difference takes it away. How many times do you subtract the right sum to get from one to the other?
8. Can taking the same number off twice turn an even number odd?
9. What if the total is odd? Show `odd-total`, then step through it.
10. So what is the least you need to compute? Show `add-once`, then step through it.
11. How many cuts does a list of `n` numbers have?

## Traps

- **Testing the left sum alone.** Ask for the difference at the middle cut, where the left sum is odd. Let them run `trap-left-parity`.
- **Counting the last position as a cut.** Ask what is on the right after the last number. Let them run `example-3`.
- **Returning `n - 1` every time.** Ask what an odd total does to every difference. Let them run `example-2`.
- **Testing for odd with `% 2 == 1`.** In C++, Java or JavaScript, ask what the remainder of a negative odd number is. If they measure each cut this way, let them run `min-size-odd`.

## Prerequisites

- Arrays and a single pass over them.
- Even and odd numbers, and what adding or subtracting an even number does to them.
