## Pattern

A running pair of values, where each new value comes from the last two. The pair slides forward one step at a time.

## Key insight

Each Fibonacci number depends only on the two before it. So a pair of values is all the state you ever need, and the list can be built one step at a time.

## Questions that lead there

1. What is the first number, and what is the second?
2. How do you get the third number from the first two?
3. Once you have the third, which of the older values can you forget?
4. What does the pair look like after one step?
5. How many steps do you need to output n numbers?

## Traps

- **Including the first number by default.** Ask what the list should hold when n is 0. Let them run `no-numbers`.
- **Starting the pair at 1 and 1.** Ask what the very first number should be. Let them run `one-number`.
- **Stopping one number short.** Ask how many numbers the loop adds when n is 3. Let them run `three-numbers`.
- **Ignoring 32-bit limits.** Ask how large the 48th number is. Let them run `overflow-count`.

## Prerequisites

- Loops with two variables updated together.
- Lists built by appending.
- Generators, or at least the idea of producing values one at a time.
