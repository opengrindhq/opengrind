## Pattern

A queue gives elements back in the order they arrived. To reverse some of them, pass them through a stack, which gives back the last one first.

## Key insight

Set the whole group, the first K elements, aside on a stack before placing any of them. The last one taken is on top, so it goes in first. The rest never touches the stack, and goes in after the group in its old order.

## Questions that lead there

1. Show `question`. Which elements changed places, and which kept their order?
2. You read the first K from the front, one at a time. How could you build the reversed group in a new list as you go?
3. Show `front-inserts`, then step through it. What do the red elements have in common, and how many are there at each step?
4. How many shifts is that for four elements? And roughly how many for 100,000?
5. Each element was placed too early. When do we first know which element belongs at the front?
6. So we set the whole group aside first. In what order do we need it back?
7. What gives back the last thing you put in? Show `set-aside`, and step until the taking stops. Which element is on top?
8. Step through the second half. Why does the rest wait until the stack is empty?
9. Suppose there is only the one queue, and no new one. Where does the group land? Show `rest-in-front`, then step through it.
10. Which moves would finish that queue, and how many are there?
11. How many times does each element move, in the group and in the rest? What does that say about the time?

## Traps

- **Reversing the whole queue.** Ask what should happen to the elements after the first K. Let them run `k-zero`.
- **Setting aside one too few.** Ask how many elements are on the stack when the taking stops. Let them run `k-two-pair`.
- **Leaving the rest in front.** Ask which element should be at the front of the answer. Let them run `rest-first-trap`.
- **Forgetting the rest.** Ask how long the answer should be. Let them run `rest-untouched`.

## Prerequisites

- Queues: add to the back, take from the front.
- Stacks: push onto the top, pop from the top.
