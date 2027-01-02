## Pattern

A single pass with a counter: check each number on its own, and add 1 when it passes.

## Key insight

Whether a number is even depends on that number alone. So we can check it, count it and forget it. Comparing `x % 2` with 0 works for zero and negative numbers too.

## Questions that lead there

1. Show `question`. Which of these six numbers are even? What about 0 and -2?
2. How would you check in code that one number is even?
3. What is the first way you would count them all? Show `keep-evens`, then step through it.
4. When the run ends, what do we use the second list for?
5. So what could we store instead of the list?
6. Start at 0 and take steps of 2 to the right. Which numbers do you land on? And to the left?
7. Show `number-line`, then step through it. Why does -2 count, and why doesn't -5?
8. What does your language give for `-5 % 2`? What would happen if we skipped only numbers with a remainder of 1? Show `looks-for-one`, then step through it.
9. Could any method skip some of the numbers and still be sure?

## Traps

- **Counting only positive numbers.** Ask: "Is -2 divisible by 2?" Let them run `negative-even-trap`.
- **Leaving out zero.** Writing `if x and x % 2 == 0` drops every 0. Ask what 0 divided by 2 leaves over. Let them run `zeros`.
- **Looking for a remainder of 1.** Counting every number whose `x % 2` isn't 1 goes wrong in C++, Java and JavaScript, where a negative odd number leaves -1. Let them run `single-odd-negative` in one of those. In Python it passes, because `-9 % 2` is 1.

## Prerequisites

- Looping over a list.
- The remainder operator, `%`.
