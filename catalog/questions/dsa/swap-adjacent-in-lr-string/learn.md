## Pattern

Two strings with some characters skipped, matched one pair at a time, with a direction check on each pair.

## Key insight

A move only swaps an X with a letter, so the L and R letters never pass each other and keep their order. Pair the letters up in order. An L may only move left, so its target must not be to its right. An R may only move right, so its target must not be to its left. If every pair passes both checks, the change is reachable.

## Questions that lead there

1. Which characters can ever move, and which ones only sit still?
2. If the L and R letters can never pass each other, what must be true of their order in the two strings?
3. Once the letters are paired up in order, which way is each one allowed to travel?
4. How do you find the next letter in each string without looking at the X characters?
5. So how many steps does one pass over both strings take?

## Traps

- **Comparing only the counts of each letter.** Ask whether `RL` can become `LR` when there is no X to swap through. Let them run `swapped-pair`.
- **Checking the direction without the order.** Ask what a letter's partner is in the other string. Let them run `order-changed`.
- **Checking the order without the direction.** Ask which way an L is allowed to move. Let them run `backward-left`.

## Prerequisites

- Walking two strings with an index each.
- Why a swap that never moves two letters past one another keeps their order.
