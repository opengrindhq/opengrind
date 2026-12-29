## Pattern

Greedy with a max-heap: take the largest saving, put back what is left, and look again.

## Key insight

Removing one letter from a count of c saves 2c − 1. That saving shrinks as the count shrinks, so the letter with the most copies left is always the best one to remove.

## Questions that lead there

1. Show `question`. What decides the cost: where the letters are, or how many there are of each?
2. With one removal, which letter would you take in this example, and what does it save?
3. Show `peel`, then step through it. Why does the first removal save more than the second?
4. If a letter has c copies left, what does removing one of them save?
5. Two letters have different counts. Which one offers the larger saving?
6. After you remove that letter, is it still the best one to take from?
7. Show `savings` at its start. Why must each column be taken from the top?
8. Step through `savings`. Could any other four numbers from this grid add up to more?
9. Show `drained`. What did this version never look at again?
10. Each step takes the largest count and puts back a smaller one. What structure makes that quick?
11. What should happen when no letters are left but removals are?

## Traps

- **Staying with the first letter.** The largest count can change after each removal. Let them run `drain-trap`, then show the picture of the drained letter.
- **Clearing the rare letters first.** Fewer different letters feels cheaper, but each rare letter saves only 1. Let them run `example-1`.
- **Letting a count go below zero.** A count of −1 still squares to 1, so the cost climbs again. Let them run `over-removal`.
- **A 32-bit cost.** One letter repeated to the limit costs ten billion. In a language with fixed-size integers, let them run `full-text`.

## Prerequisites

- Counting letters in an array or a hash map.
- A heap, also called a priority queue: what it gives you, and what adding and removing cost.
