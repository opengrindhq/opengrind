## Pattern

Sort, then keep the longest run that ends at each final value, and let each element extend two of them.

## Key insight

To grow a run, only its last value and its length matter. So one number for each final value is enough, and an element can wait to be "stay" or "rise" until later elements show which was better.

## Questions that lead there

1. Show `question`. Which numbers can each of these elements end as? How many can you pick?
2. Suppose you tried every way to raise or not raise. How many ways is that for 40 elements?
3. In `nums = [5, 5, 8, 7]`, should a 5 stay or rise? Can you tell before seeing the other elements?
4. You have a run that ends at 6. What do you need to make it longer? Does it matter which elements are in it?
5. So what is worth remembering for each final value?
6. An element with value 7 arrives. Which run can it extend if it stays? Which if it rises?
7. In what order should the elements arrive, so the run below is always ready?
8. Show `best-ending`, then step through it. Before the second step, ask what the second 5 can do that the first couldn't.
9. At the last step, why is the answer the 4 and not the number stored last?
10. What if we dropped the repeated 5 at the start? Show `merged`, then step through it.

## Traps

- **Merging equal values.** Ask: "Can two 1s end as 1 and 2?" Let them run `trap-two-ones`.
- **Using one element twice.** Writing the "stay" result before reading for "rise" lets an element follow itself. Let them run `single-element`, which then returns 2.
- **Skipping the sort.** An 8 placed before the 7 finds no run to extend. Let them run `example-3`, which then returns 3.
- **Never raising anything.** Counting only values already in the array misses the gaps a raise can fill. Let them run `even-pairs`, where every element counts.

## Prerequisites

- Sorting an array.
- A hash map, or an array indexed by value.
- Building an answer from the answers to smaller questions.
