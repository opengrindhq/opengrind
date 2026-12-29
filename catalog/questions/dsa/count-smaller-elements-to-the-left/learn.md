## Pattern

A linear scan with a counter: check each value on its own, and add one for each that passes.

## Key insight

Whether one value counts depends only on that value and `arr[k]`. So one look at each position before `k` is enough, in any order.

## Questions that lead there

1. Show `question`. Which positions are we allowed to count, and which value do we compare them with?
2. The 1 and the 3 are smaller than 5 too. Why don't they count?
3. If the values before `k` were in sorted order, where would the smaller ones be?
4. Show `sorted-left`, then step through it. Why is it safe to stop at 6?
5. What did the sort cost, and did the question need the values in order?
6. Take one value on the left. What do you need to know to decide if it counts?
7. Show `under-the-line`, then step through it. What does the line stand for?
8. The first value, 6, is above the line. Can we stop there, as we did in the sorted copy?
9. What happens when `k` is 0?

## Traps

- **Counting the whole list.** Ask: "Which side of position k is that value on?" Let them run `first-of-two-biggest`.
- **Stopping at the first value that is not smaller.** That needs sorted values, and these are not. Let them run `mixed-order`.
- **Comparing the wrong way round.** Counting the larger values gives 0 on a rising list, where the answer is 5. Let them run `increasing`.
- **Sorting the list itself.** The value at position k changes, and values from the right move in. Let them run `decreasing`.
- **Counting position k too.** With "smaller or equal" and a loop that includes k, the value counts itself. Let them run `single`.

## Prerequisites

- Reading a list by position, counting from 0.
- A loop that stops before a given position.
- For the first approach: what sorting does, and that it takes O(k log k) time.
