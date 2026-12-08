## Pattern

Two collections that match except for one item. Whatever appears in both can be set aside.

## Key insight

Items that appear in both strings can be paired off and removed. What is left is the extra letter. A pairing trick does this without counting or sorting, because a value combined with itself gives zero.

## Questions that lead there

1. If you could remove every letter the two strings share, what would be left?
2. How do you check that a letter is shared when it repeats?
3. Is there an operation that makes a pair of equal values disappear without storing anything?
4. What do you get if you combine every letter code, in any order, with that operation?

## Traps

- **Checking only membership.** Ask: "What if the extra letter is already in s?" Let them run `added-repeat`.
- **Forgetting the last letter.** Ask: "What if the extra letter sorts after every letter of s?" Let them run `added-largest`.
- **An empty first string.** Ask what the answer is when s has no letters at all. Let them run `empty-s`.

## Prerequisites

- Strings as sequences of characters, and their character codes.
- The bitwise XOR, and why a value XOR-ed with itself is zero.
