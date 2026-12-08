## Pattern

Build the answer piece by piece, and remember which partial builds have already been tried.

## Key insight

Once a set of sticks is placed, only two things matter for what comes next: which sticks are used, and how much of the current side is filled. Since the second is set by the first, each set of sticks needs one yes or no answer. Name every set with a bitmask and build the full set from smaller ones.

## Questions that lead there

1. What must the total length be before four equal sides are possible at all?
2. If you place sticks one side at a time, what do you need to know to place the next stick?
3. Does the order you placed the same sticks in change what can come next?
4. How many different groups of sticks are there, for 15 sticks?
5. How can you name each group, and how do you build a group from a smaller one?

## Traps

- **Taking the longest stick to the shortest side.** Ask whether that choice can ever run out of room for a later side. Let them run `greedy-trap`.
- **Trusting the total.** A total that divides into four sides is needed but not enough. Let them run `five-equal-trap`.
- **Long sticks near the limit.** A total that divides into four and no stick too long still isn't enough. Let them run `value-limit-trap`.

## Prerequisites

- Bit operations, including testing and setting one bit of a number.
- Dynamic programming over a small set of states.
- Backtracking, as a first idea to compare against.
