## Pattern

Complement counting: count every pattern, then take away the few with no collision. The power comes from repeated squaring.

## Key insight

If the directions are mixed, some clockwise monkey has an anticlockwise one right after it, and the two cross. So only two patterns have no collision: all clockwise and all anticlockwise. The answer is `2^n - 2`, modulo `10^9 + 7`.

## Questions that lead there

1. Show `question`. How many ways can one monkey move? How many patterns do five monkeys have?
2. How would you check one pattern for a collision? What two things must you look for?
3. Show `every-pattern`, then step through it. Which patterns turn green?
4. On a square, can monkeys collide and still land on four different corners? Once they have tried, show `swaps`.
5. Which is easier to count: patterns with a collision, or patterns without one?
6. Show `safe` at its mixed stage. Going round the ring, where must two monkeys cross? Is there such a place in every mix?
7. So which patterns have no collision? Show the rest of `safe`. What is the answer for `n` corners?
8. `n` can be a billion. If you know the ways for 8 monkeys, how do you get the ways for 16 with one multiplication?
9. Show `wall`, then step through it. Why do the green bricks count every monkey once?
10. What can go wrong when you subtract 2 from a remainder?

## Traps

- **Checking only the corners.** Ask: "Two neighbours swap corners. Did they collide?" Let them run `four-corners`, where this gives 12 and not 14.
- **Forgetting the modulo.** Ask how big the count is for 40 monkeys. Let them run `forty-corners`.
- **A negative answer.** In C++, Java and JavaScript, subtracting 2 from a remainder of 1 gives -1. Let them run `power-is-one`.
- **Products that don't fit.** Two remainders multiplied can be close to `10^18`. In C++ and Java, 32-bit variables fail `max-corners`. So do plain numbers in JavaScript, which need `BigInt`.

## Prerequisites

- Counting choices by multiplying them.
- The remainder of a division, and taking it after each multiplication.
