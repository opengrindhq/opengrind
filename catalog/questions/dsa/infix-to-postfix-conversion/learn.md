## Pattern

Rewrite a written order into a different order by holding back the operators that are not ready to leave.

## Key insight

An operator can be written out once every waiting operator that binds at least as tightly has gone. The right moment is decided when the next operator arrives, and an opening bracket blocks everything outside it.

## Questions that lead there

1. Where does each operand go in the output, and why does it never wait?
2. Take `a+b*c`. Which operator must come out first, and what decides that?
3. If plus and times both wait and minus arrives, which one leaves first?
4. What is the difference between `a-b-c` and `a^b^c` in what should wait?
5. How does a closing bracket tell you what to write out?

## Traps

- **Ignoring precedence.** Ask: "Should the plus come out before the times?" Let them run `mixed-precedence`.
- **Grouping powers from the left.** Ask how a chain of powers should group. Let them run `power-chain`.
- **Grouping minus from the wrong side.** Ask what a chain of minus signs means. Let them run `minus-chain`.
- **Operators leaking out of brackets.** Ask what a bracket should do to waiting operators. Let them run `nested-brackets`.

## Prerequisites

- Reading a string one character at a time.
- Stacks: push, pop, and reading the top.
- Operator precedence and associativity.
