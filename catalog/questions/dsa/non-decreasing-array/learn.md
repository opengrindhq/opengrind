## Pattern

A greedy scan with one allowed change. It compares neighbours and settles a drop using only the values right beside it.

## Key insight

A drop is mended only by changing one of its own two values: the left one comes down, or the right one goes up. The value before the drop can block the first, and the value after it can block the second.

## Questions that lead there

1. Show `question`. Where does this list break the rule?
2. The new value can be any integer. How could you test one position without trying them all? Show `remove-each`, then step through it.
3. What does that cost for 10,000 values?
4. Look at the pair that goes down. Which values could you change to mend it? Would changing any other value help?
5. If the left value comes down, how far must it go? Which neighbour could that upset? Show `lower-fits`, then step through it.
6. In the first example, what stops the left value coming down? What else could you change? Show `raise-fits`, then step through it.
7. Can one drop be impossible to mend? Try 3, 4, 2, 3. Then show `both-blocked`.
8. Once the change is used, what does another drop tell you? Show `second-drop`, then step through it.
9. What if the drop is at the first pair, or the last?

## Traps

- **Counting drops.** Ask: "Does one drop always have a repair?" Let them run `trap-no-fix`.
- **Always lowering the left value.** Ask: "What does the value before the drop allow?" Let them run `trap-raise-needed`.
- **Always raising the right value.** Ask: "What does the value after the drop allow?" Let them run `drop-at-start`.
- **Counting equal neighbours as a drop.** Equal values are in order. Let them run `all-equal`.

## Prerequisites

- Reading a list by index and comparing neighbours.
- Saying why a local choice is safe, at least informally.
