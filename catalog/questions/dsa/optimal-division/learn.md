## Pattern

Greedy: see the expression as one fraction, then give every number its better side of the line.

## Key insight

Dividing by a fraction turns it over. One bracket around everything after the first number leaves only the second number below the line, and every later number multiplies.

## Questions that lead there

1. Show `question`. What can you change here, and what is fixed?
2. Whatever brackets you add, one division happens last. What does it do to the list?
3. You want that last division to give a large value. What do you want from its first part? And from its second part?
4. So what must you keep for every stretch of the list? Show `every-stretch`, then step through it.
5. On the last step, where did the last division fall? What is special about the bracket it leaves?
6. With no brackets at all, which numbers make the value smaller? Show `flip` up to the first fraction.
7. Now look at the bracket alone. What happens to its two rows when you divide by it? Show the rest of `flip`.
8. Which number can never leave the lower row, and why?
9. All the numbers are at least 2. Why does that settle where each one should go?
10. Show `write-the-answer`, then step through it. Ask which side each number lands on before each step.
11. What should you return for two numbers? And for one?

## Traps

- **A bracket around one number.** With two numbers, the bracket holds a single number and must go. Let them run `two-numbers`.
- **Opening the bracket one number late.** The third number then divides. Let them run `three-numbers`, where the bracket would hold one number and vanish.
- **Leaving the brackets out.** Every number after the first then divides. Let them run `example-1`.
- **Keeping only the largest value of each stretch.** The second part has to be small. Ask what they would divide by, then let them run `example-1`.
- **Dividing as whole numbers in the first approach.** Small values become zero, and the next step divides by it. Let them run `example-1`.

## Prerequisites

- Dividing by a fraction is multiplying by it turned over.
- Building a string in a loop.
- For the first approach, filling a table from short stretches to long ones.
