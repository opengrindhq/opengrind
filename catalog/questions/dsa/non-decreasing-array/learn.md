## Pattern

One pass with one allowed change. Each place that breaks the order is a decision, and the decision only looks at the values right next to it.

## Key insight

At a drop, lowering the left value is the cheapest repair whenever the value before it still fits below the right value. Only when it does not fit is the right value the one to raise, and then only the pair after it needs checking.

## Questions that lead there

1. Take a list with exactly one drop. Can you always repair it? Try to find one where you can't.
2. In a drop like 3, 4, 2, what goes wrong if you lower the 4?
3. Which neighbour of the drop limits how low the 4 can go?
4. If the 4 can't go down, which value can you move, and up to where?
5. Once the one change is spent, what does a second drop tell you?

## Traps

- **Counting drops.** Ask: "Does one drop always have a repair?" Let them run `trap-no-fix`.
- **Always lowering the left value.** Ask: "What does the value before the drop allow?" Let them run `trap-raise-needed`.
- **Forgetting the first position.** A drop at index 0 can always be repaired by lowering. Let them run `drop-at-start`.
- **Strict comparison.** Equal neighbours are in order, so a run of equal values has no drop. Let them run `all-equal`.

## Prerequisites

- Reading a list by index and comparing neighbours.
- Saying why a local choice is safe, at least informally.
