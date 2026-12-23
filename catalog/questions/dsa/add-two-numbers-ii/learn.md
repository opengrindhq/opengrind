## Pattern

A stack to reverse the order: read the digits forwards, then use them backwards to add column by column with a carry.

## Key insight

Adding starts at the ones digit, but each list ends with it. A stack gives back the newest digit first, so popping both stacks yields the columns from the ones up. Each new digit goes at the front of the answer, which puts it back in reading order.

## Questions that lead there

1. Show `question`. Which number does each list stand for? Which node holds the ones digit?
2. Why not turn each list into an integer and add those? What if a list has 100 digits?
3. Add 9742 and 586 on paper. Which column do you start with, and why not the first one?
4. On a list you can only follow links forward. What could hold the digits so that the last one read comes out first?
5. Show `turn-round`, then step through it. Which digit is on top at the end? What will the next pop give?
6. With one stack for each list, what does one pop from each give you? Does it matter that the numbers have different lengths?
7. Given a column's total, which part is a digit of the answer, and which part moves on?
8. The answer's ones digit is found first. Where must the next digit go, before it or after it?
9. Show `columns`, then step through it. Before each step, what will the total be, and what will be carried?
10. What does a list add once its stack is empty?
11. At the last step both stacks are empty. Why is there still a node to write? So when exactly may the loop stop?
12. How many pushes and pops are there for lists of m and n nodes? What do the stacks cost in space?

## Traps

- **Dropping the last carry.** Ask what is still in hand when both stacks are empty. Let them run `carry-chain`.
- **Lining the numbers up at the front.** Ask which digit of 12 the 3 should be added to. Let them run `short-front-trap`.
- **Adding new nodes at the end.** Ask which digit is found first, and where it belongs in the answer. Let them run `example-1`.
- **Popping an empty stack.** Ask what the shorter number adds once its digits have run out. Let them run `example-2`.

## Prerequisites

- Walking a linked list node by node, and linking a new node in front of its head.
- Stacks: the last item pushed is the first one popped.
- Adding on paper with a carry.
- Getting the ones digit and the tens digit of a number with division and remainder.
