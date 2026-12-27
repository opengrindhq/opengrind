## Pattern

A stack for a nested expression, read from the right, so every part is finished before the condition that needs it.

## Key insight

Both branches of a condition lie to its right. Read from the right, the true branch is finished last, so it is on top of the stack. The false branch is the one just under it.

## Questions that lead there

1. Show `question`. Which letter is the root, and where does its true branch start?
2. Where does the true branch end when it holds another condition? Show `which-colon`, then step through it.
3. Stop at the first colon. Which question mark does it belong to, and how does the count tell you?
4. Once the two branches are cut out, how would you build each one? Show `split`, then step through it.
5. How many boxes is `c` read in? What happens when conditions nest thousands deep?
6. Before you can build a condition's node, what must be ready? Where in the string is it?
7. So from which end would you read? What do you do with a finished subtree whose condition hasn't come yet?
8. Reading from the right, which branch of a condition is finished last? Show `from-the-right`, then step through it.
9. The tree is built. How do you write it as a list and keep the place of a missing child? Show `write-list`, then step through it.

## Traps

- **Splitting at the first colon.** Ask which question mark that colon belongs to. Let them run `left-chain-small`.
- **Swapping the two branches.** Ask which one was finished last. Let them run `example-1`.
- **Taking every letter before a sign as a condition.** A letter before a colon ends a branch. Ask what comes right after a condition. Let them run `example-1`.
- **Leaving out the missing children.** Ask how a reader of the list would know whose children come next. Let them run `example-3`.

## Prerequisites

- Binary trees, with left and right children.
- Stacks: adding and removing at the top only.
- A level-order walk with a queue.
