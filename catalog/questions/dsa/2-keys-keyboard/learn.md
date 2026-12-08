## Pattern

A count that is built by multiplying: the screen grows by whole copies, and the cost is measured in steps.

## Key insight

One copy and its pastes multiply the screen by a whole number, and cost that number in steps. Multiplying by a composite number costs no less than multiplying by its prime parts in turn. So the answer depends only on the prime factors of n.

## Questions that lead there

1. Reach 4 letters by hand. How many steps did it take, and what could you have done differently?
2. What does one copy and two pastes do to a screen of 3 letters? How many steps was that?
3. If n = a × b, which costs more: multiplying by a and then by b, or by a × b in one go?
4. Take the pieces of n that cannot be split any further. What are they?
5. How do you find those pieces for a number near 1000?

## Traps

- **Counting the factors.** Ask: "How many prime factors does 8 have, counted with repeats? How many steps does it take to reach 8?" Let them run `eight`.
- **Stripping only 2 and 3.** Ask: "What does your method do with a leftover 25?" Let them run `twenty-five`.
- **Forgetting n = 1.** Ask: "Do you need any steps to show one letter?" Let them run `one-letter`.

## Prerequisites

- Integer division and remainders.
- Trial division up to the square root.
- Recognising that a product can be built up step by step.
