## Pattern

Repeat a step while a lookup succeeds, and return the value where the lookup first fails.

## Key insight

Each doubling depends on whether the new value is present. Presence is a question you can answer quickly once the values are in a structure built for it.

## Questions that lead there

1. Walk the first example by hand. What is the first value you look for?
2. After you find it and double it, what is the next value to look for?
3. How do you know when to stop?
4. How many times can you check a list for a value before the cost starts to matter?
5. Does it matter how the values are arranged in nums, or only which values are present?

## Traps

- **Doubling once.** Ask: "After the first doubling, what do you look for next?" Let them run `doubled-twice`.
- **Scanning in order.** Ask: "Could the value you need be earlier in the list than the one you just matched?" Let them run `chain-in-the-middle`.
- **Expecting the answer to stay inside the list's range.** Ask: "What if the largest value in nums is the one that gets doubled?" Let them run `top-value`.
- **Skipping over a missing link.** Ask: "If 2 is in the list but 4 is not, should 8 matter?" Let them run `gap-in-chain`.

## Prerequisites

- Loops and a stop condition.
- Using a set or hash table to test membership.
