## Pattern

Repeated division or multiplication by a fixed number, then a check of where you ended up.

## Key insight

The powers of three inside a 32-bit range all divide the largest one in that range. No other number does. So one divisibility test answers the question without any loop.

## Questions that lead there

1. Which numbers in the range between two powers of three can ever be a power of three?
2. What does dividing a power of three by three leave you with, and when do you stop?
3. Which powers of three fit inside 32 bits? Which is the largest?
4. If a number divides that largest power, what can you say about its prime factors?
5. What must you check first so that zero and negative numbers do not break the test?

## Traps

- **Any multiple of three.** Ask whether six is a power of three. Let them run `divisible-trap`.
- **Forgetting one.** Ask whether three to the power zero counts. Let them run `one-trap`.

## Prerequisites

- Division and remainders.
- Powers of an integer.
