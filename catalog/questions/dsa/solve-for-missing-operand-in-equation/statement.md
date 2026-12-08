You are given a list of equations. Each equation is a string with no spaces, in the form `a+b=c`, where `a`, `b` and `c` are integers written in decimal. Exactly one of the two operands `a` and `b` has been replaced by the letter `x`, so each equation is either `x+b=c` or `a+x=c`.

A negative number is written with a minus sign in front of it, so `x+-4=3` means x plus negative four equals three.

For each equation, find the integer that `x` stands for. Return the answers as a list, in the same order as the equations.

## Constraints

- `1 <= equations.length <= 10^4`
- Each equation has the form `x+b=c` or `a+x=c`, with no spaces.
- Every number written in an equation, the known operand and `c`, is between `-10^9` and `10^9`, inclusive.
- Each answer fits in a 32-bit signed integer.
