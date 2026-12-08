## Try every order, operator and bracketing

With four cards, every expression has one of five bracket shapes. Try each order of the cards and each choice of three operators. For each one, evaluate all five shapes, and report true if any of them equals 24. Skip a shape that divides by zero.

There are 24 orders, 64 operator choices and 5 shapes, so about 7,700 evaluations. The time and space are constant, because the input always has four cards. The method is complete, but it writes out every shape by hand.

## Combine two cards at a time

Every expression is built by combining two numbers into one, then combining that result with another number, until one number is left. So take any two of the current numbers, combine them with one operation, and recurse on the list that is one shorter. When one number is left, check whether it is 24.

Try both orders of each pair. That makes `a − b` and `b − a` both appear, and `a ÷ b` and `b ÷ a` too, skipping division by zero. The brackets come from the order of the combining, so they never have to be written out.

Walk through `[1, 3, 4, 6]`:

- Combine 3 and 4 into 3 ÷ 4 = 0.75. The list is now 1, 0.75, 6.
- Combine 1 and 0.75 into 1 − 0.75 = 0.25. The list is now 0.25 and 6.
- Combine 6 and 0.25 into 6 ÷ 0.25 = 24.

So the answer is true. The expression is 6 ÷ (1 − 3 ÷ 4).

For four cards this does a fixed amount of work, so time and space are constant. The Python code uses exact fractions. The other languages use floating point with a small tolerance, which is safe here, because the values stay small and a non-24 result is never that close to 24.
