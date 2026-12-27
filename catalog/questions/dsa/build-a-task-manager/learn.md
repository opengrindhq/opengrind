## Pattern

A max-heap with lazy deletion: leave an outdated entry where it is, and throw it away only when it reaches the front.

## Key insight

An edit or a removal makes an old entry wrong, and finding it inside the heap would take a search. It can do harm only from the front. So compare the front entry with the task's priority now before trusting it.

## Questions that lead there

1. Show `question`. After the edit and the removal, which tasks are left, and which one runs first?
2. What is the least we must store to answer every call correctly? Show `scan`, then step through it.
3. How many times was task 14 read? What would that cost with 100,000 tasks and as many `exec_top` calls?
4. Which single task does `exec_top` need? What keeps the best item ready without reading the rest?
5. Two tasks can share a priority. So what must each entry hold, and how do two entries compare?
6. Show `whole-test`, and stop before the edit. Task 12 goes from 9 to 4. Where is its old entry, and what would it cost to find it in a big heap?
7. Suppose we leave it there and add a new one. When could the old entry give a wrong answer?
8. How can we tell that the front entry is stale? What does a removed task look like in that check?
9. Show `front-check`, then step through it. Why is no task lost when an entry is thrown away?
10. One `exec_top` can throw away many entries. How many can all the calls together throw away?

## Traps

- **Forgetting the tie.** Ordering by priority alone lets either task run first. Let them run `tie-break-trap`, where user 2 is right.
- **Trusting the front.** Ask what the task list says for that task. Let them run `edit-lowers-leader`: without a check it returns user 1 first, and the answer is user 2.
- **Checking only that the task exists.** An edited task still exists, but its old entry is wrong. `edit-lowers-leader` catches this one too.
- **Throwing away only one stale entry.** Ask what is in front after the first one goes. Let them run `example-4`, where two wait in a row.
- **Keeping a set of finished ids to skip.** Ask what happens when a new task takes an old id. Let them run `reuse-an-id`: the new task is skipped, and the second `exec_top` returns -1, not 7.
- **Lowest priority in front.** Many languages' heaps put the smallest item first. Let them run `priorities-rise-with-id`.

## Prerequisites

- A dictionary that finds a value by its key.
- A heap: adding an entry or taking the front one in O(log n).
- Comparing pairs: first by one value, then by the other on a tie.
