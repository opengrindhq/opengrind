You are given a string expression. It holds non-negative whole numbers joined by the operators +, - and *, and it has no parentheses. The expression starts and ends with a number, and each operator sits between two numbers.

Parentheses can be placed around any group of neighboring numbers and operators, and they can be nested. A way is decided by which two parts each operator joins. Extra parentheses that change nothing, such as around a single number or around the whole expression, do not make a new way. Each way gives one value.

Return the value of every way of placing the parentheses. Keep one entry per way, so the same value can appear more than once. The order of the answer does not matter.

## Constraints

- 1 <= expression.length <= 20
- The expression holds only digits and the operators +, - and *.
- Each number is a whole number from 0 to 99, with no sign.
- Every value in the answer fits in a 32-bit integer.
