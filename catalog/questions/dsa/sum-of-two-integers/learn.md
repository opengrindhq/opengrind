## Pattern

Add with bit operators, every column at once. Each round splits the sum into the part with nothing carried and the carries owed, and adds those two the same way, until no carry is left.

## Key insight

XOR gives each column's sum with nothing carried: a one where exactly one of the two bits is a one. AND finds the columns where both bits are one, and a left shift by one moves each owed carry to the column it goes to. So a plus b equals (a XOR b) plus ((a AND b) shifted left), the same task with a new pair. Each round moves the carry at least one column left, so inside 32 bits it runs out.

## Questions that lead there

1. Show `question`. How do you add two numbers by hand, one column at a time? What changes in binary, where a column holds only a zero or a one?
2. In one column, what do two bits make if you ignore the carry? Which operator gives exactly that?
3. Which columns owe a carry, and which operator finds them? Where does each carry belong?
4. If you now have a total with nothing carried and a row of carries, how do you combine them without plus?
5. Show `carry-loop` and step through it on 7 and 1. At each step, what do total and carry still add up to? Watch the green one move left.
6. When can you stop, and why must that moment come?
7. How is a negative number stored? What happens to the carry in a language whose integers have no top bit?

## Traps

- **Dropping the carries.** Ask: "What should 6 plus 6 give, and what does XOR alone give?" Let them run `equal-positive`.
- **Doing only one round.** Ask: "After one round, can a carry still be owed?" Go back to the second step of the carry picture, then let them run `carry-chain`.
- **Negative numbers in Python.** Ask: "How many ones does minus one have in Python, and where would its carry stop?" Let them run `minus-one-and-one`.

## Prerequisites

- Binary numbers, and how negative numbers are stored in two's complement.
- The bitwise operators AND, XOR and left shift.
