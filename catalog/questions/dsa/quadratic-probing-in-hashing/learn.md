## Pattern

Simulating a rule step by step, with a set that remembers where the current key has already looked.

## Key insight

Every try is measured from the key's home slot, and a key gives up the first time a slot repeats. A set of the slots this key has tried tells you that in one look.

## Questions that lead there

1. Show `question`. With 5 slots, where does the key 10 start? And 15?
2. Slot 0 is full when 15 arrives. Which slot does the rule try next?
3. The key 20 finds slots 0 and 1 full. Where does it look now, and from which slot do you count? Show `jumps`, then step through it.
4. Take 4 slots, and the key 5 with slots 0, 1 and 2 full. Which slots does it try, in order?
5. What does the rule say to do when slot 1 comes up again?
6. How would you notice a repeat with only a list? How much of the list do you read on each try?
7. What could answer "have I been here?" in one look? Show `repeat`, then step through it.
8. When the next key arrives, what should happen to that set?
9. Could we drop the check and just give every key n tries? Show `missed-repeat`, then step through it.
10. How do you know the loop always ends?

## Traps

- **Moving one slot at a time.** Slots one and two after home are not the rule's slots. Let them run `linear-trap`: the key 14 lands in slot 2 instead of slot 4.
- **Jumping from the slot just tried.** The square is added to the home slot every time. Let them run `example-1`: the key 20 comes back to slot 0 and gets skipped.
- **Missing the repeat.** A fixed number of tries can go past it and reach a new slot. Let them run `repeat-then-new`: the key 9 lands in slot 7 but should be skipped.
- **Keeping one set for all keys.** The set must be empty for each new key. Let them run `example-1`: the key 15 is skipped because the key 10 tried slot 0.
- **Skipping a key that is already stored.** Each copy gets its own slot. Let them run `example-3`: the second 3 belongs in slot 1.

## Prerequisites

- Arrays, and reading or writing one position.
- The remainder of a division.
- A set: adding a value and asking whether it is there.
