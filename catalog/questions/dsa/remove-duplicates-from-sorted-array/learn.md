## Pattern

One pass over a sorted list, keeping each value that differs from the last one kept.

## Key insight

In a sorted list, every copy of a value sits right next to the others. So a value is new exactly when it differs from the last value you kept. You never need to look further back.

## Questions that lead there

1. In a sorted list, where can the copies of one value be?
2. If you keep a list of answers as you go, what do you compare each new value with?
3. What should the first value do, when there is nothing kept yet?
4. What happens at the very end of the list? Is the last value always kept?
5. Could a set help you here? What does it cost, and what does sorting save you?

## Traps

- **Starting with a placeholder.** Ask: "If you start with zero as the last kept value, what happens to a leading zero?" Let them run `zeros`.
- **Wrapping around.** Ask: "What does index minus one point to on the first value?" Let them run `all-equal`.
- **Forgetting the end.** Ask: "Does the last value of the list always end up in the answer?" Let them run `ends-repeat`.

## Prerequisites

- Lists and one pass over them.
- Why sorted order makes equal values neighbours.
