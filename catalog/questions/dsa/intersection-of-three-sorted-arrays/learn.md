## Pattern

Three pointers, one through each sorted list, where each step keeps a shared value or drops one that can't be shared.

## Key insight

If the three fronts are not all equal, the smallest can't be shared. Some list has a larger front, and that list only goes up, so it has no copy of the smallest left. Drop the smallest from every list that has it at the front, and let the other lists wait.

## Questions that lead there

1. Show `question`. Which values are in all three lists? How did you check one of them?
2. How would you find every shared value with no cleverness at all? Show `every-triple`, then step through it.
3. How many triples is that with 1,000 values in each list? Which of them were hopeless from the start?
4. Show `walk`, but do not step yet. The fronts are 1, 2 and 1. Could the second list still hold a 1 further on?
5. So which value can go for good, and from which lists?
6. Should the list with the larger front move too? What could it lose?
7. What do you do when all three fronts are equal? Step through the rest of `walk`.
8. When can you stop, and why don't the gray values matter?
9. What if the largest front were dropped instead? Show `wrong-drop`, and step until a value turns red.
10. How many steps can the walk take at most?

## Traps

- **Dropping the largest front.** Ask which front the other lists can still climb to. Let them run `max-advance-trap`.
- **Stopping at the first shared value.** Ask what happens after a value is kept. Let them run `two-common`.
- **Moving all three indexes every time.** Ask what the lists with larger fronts are waiting for. Let them run `example-1`.
- **Forgetting the third list.** Ask whether a value in two of the lists is enough. Let them run `subset`.

## Prerequisites

- Moving an index through a list with a while loop.
- Finding the smallest of three numbers.
