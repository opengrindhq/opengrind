## Pattern

Dynamic programming with two running counts, one for each choice at the current index.

## Key insight

Whether an index fits depends only on its own choice and the choice just before it. So the whole past shrinks to two counts: the fewest swaps with this index kept, and the fewest with it swapped.

## Questions that lead there

1. Show `question`. What are you allowed to do at one index, and what must be true at the end?
2. When would you swap an index? Show `only-when-forced`, then step through it. Which index should have been swapped, and did anything look wrong there?
3. If you tried every choice at every index, how many combinations is that?
4. Say index `i-1` is settled. Which numbers do you compare to know whether index `i` fits?
5. Suppose both lists rise straight across from one index to the next. What happens if you swap only one of the two?
6. Suppose they rise only when you cross over. What must the two choices be then?
7. So what is the least you need to remember about everything before index `i`?
8. What are those two counts at index 0?
9. Show `two-counts`, then step through it. Before each step, ask which boxes will be tinted alike. What happens at the index where both orders rise?
10. At index 3, keeping is cheaper. Why isn't it part of the best answer?

## Traps

- **Swapping only when a number is out of order.** Ask what that swap does to the next index. Let them run `greedy-swap-trap`.
- **Making the first list the smaller one.** Ask whether the two lists are ever compared with each other in the task. Let them run `smaller-first-trap`.
- **Trying the crossing order only when straight fails.** Ask what happens when both rise. Let them run `both-orders-hold`.
- **Starting the swapped count at 0.** Ask what swapping index 0 costs. Let them run `min-size-one-swap`.
- **Storing the new kept count before working out the new swapped one.** Ask which index each count belongs to at that moment. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running best while you walk a list.
