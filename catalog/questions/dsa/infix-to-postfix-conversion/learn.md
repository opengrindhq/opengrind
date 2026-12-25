## Pattern

One pass with a stack of operators that wait: each is written once its right side is finished.

## Key insight

The next operator tells you whether a waiting one is finished. If it binds tighter, the waiting one must keep waiting. If it binds equally or less, the waiting one is written. An open bracket hides everything outside it, and a power sign waits behind an equal one.

## Questions that lead there

1. Show `question`. What happens to the order of the operands? So when can you write each one?
2. In a plus b times c minus d, you have just read the plus. Why can't you write it yet?
3. You reach the times. Who gets b, the plus or the times? So which of the two must be written first?
4. Now the minus arrives. Which waiting operators are finished, and in what order do they leave? Show `waits`, then step through it.
5. What would go wrong if every new operator pushed out the one before it? Show `too-soon`, then step through it.
6. In a times, open bracket, b minus c, close bracket, plus d, the times binds tighter than the minus. Why mustn't the minus push it out? Show `wall`, then step through it.
7. What does a closing bracket tell you about the operators inside?
8. Two to the power three to the power two: which power is worked out first? What must the second sign do when it meets the first? Show `power`, then step through it.
9. How many times can one operator go on the stack and come off? What does that make the cost?

## Traps

- **Ignoring how tightly operators bind.** Ask: "Should the plus come out before the times?" Let them run `mixed-precedence`.
- **Grouping powers from the left.** Ask how a chain of powers should group. Let them run `power-chain`.
- **Leaving an equal minus waiting.** Releasing only operators that bind strictly tighter groups a chain of minus signs from the right. Let them run `minus-chain`.
- **Looking past an open bracket.** Ask what the minus inside may do to the times outside. Let them run `example-4`.
- **Forgetting the operators still waiting at the end.** Let them run `plain-sum`.

## Prerequisites

- Reading a string one character at a time.
- Stacks: adding, taking off, and reading the top.
- Which arithmetic operators go first, and how equal ones group.
