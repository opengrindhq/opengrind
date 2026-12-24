## Try every order, operator and bracketing

The cards can go in any order, with any operators between them. Brackets can then change the result again. There is no sign of which choice leads to 24.

The simplest way is to try them all. Take one order of the cards and three operators. Four numbers can be bracketed in only five ways, so work out all five. The picture below does this for the first example.

<figure data-figure="five-shapes"></figure>

There are 24 orders, 64 choices of operators and 5 shapes. That makes at most 7,680 results, which is quick. A shape that divides by zero has no result, so skip it.

Nothing is missed, but every shape is written out by hand. It is easy to forget one, such as the shape made of two pairs. Five cards would need 14 shapes, all of them new code.

## Combine two cards at a time

Look at any finished expression. One of its operators is used first. It takes two numbers and leaves one. So we have a list with one number fewer, and the same question to ask about it.

**Combining two numbers turns the question into the same question on a shorter list.** The picture below builds one expression. Watch the brackets on the right. They come from which numbers are combined first, and nobody picks them.

<figure data-figure="shorter-list"></figure>

We don't know which pair goes first, so we try each one. Combine the pair, then solve the shorter list with a recursive call. If that call fails, come back and try the next result. When one number is left, compare it with 24.

The picture below runs the whole search on the first example. Watch the grid: a list of two numbers is finished once its eight results are in.

<figure data-figure="every-pair"></figure>

Searching like this, and undoing a choice that fails, is called backtracking.

### Why nothing is missed

Every expression uses a first operator, then a second, then a third. The search tries every pair with every operator at each of those points. So it passes through every expression, whatever its brackets.

The two loops pick each pair both ways round. That matters for `-` and `/`. The cards `2, 2, 3, 5` make 24 as 3 × (2 × 5 − 2). It needs 10 − 2, so code that only tries 2 − 10 loses it.

### Keep the fractions

Some cards reach 24 only through a fraction. The cards `1, 5, 5, 5` are one case. The picture below works out the expression the search finds for them.

<figure data-figure="keep-fractions"></figure>

The Python code holds exact fractions. The other languages hold decimals, which are slightly off, so they accept a result within a millionth of 24. That is safe here: the nearest miss four cards can make is 1/9 away.

Division by zero needs a check too. The cards `1, 1, 1, 1` make 1 − 1 = 0 straight away. The code leaves out `a / b` whenever `b` is zero.

### Cost

Count each pair both ways round. A list of four has 12, a list of three has 6 and a list of two has 2. Each pair gives at most four results. That is at most 48 × 24 × 8 = 9,216 final numbers.

The input always has four cards, so this is O(1) time. The calls go four deep at most, so it is O(1) space. With `n` cards the work would grow very fast, because each extra card multiplies it by every pair in a longer list.
