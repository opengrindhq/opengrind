## Walk down the reports, searching the list each time

An entry names only the direct subordinates. The people further down are in the list too, but nothing in this entry points at them.

So follow the ids. Add the given employee's importance, and keep the ids of their reports. Each of those has an entry of its own, which may name more ids. Go on until no id is left to add.

The ids still to add wait on a stack, a list where the last one put on is the first one taken off. To find an employee, read the list from the top until their id turns up.

The picture below asks about employee 9. In the grid, each step tints the entries it had to read.

<figure data-figure="search"></figure>

The total is right, but every search starts at the top again. When all `n` employees count, a search reads about half the list on average. That is O(n²) time: about 2 million reads for 2,000 employees. The stack holds at most `n` ids, so the space is O(n).

## Index by id, then walk the reports with a stack

Reading the list once is enough to learn where everyone is. Put each employee in a hash map, a store that finds a value by its key in one lookup. The key here is the id.

The walk stays the same: take an id, add that importance, put their direct reports on the stack. Only the search is gone. Watch the top row in the picture below, where each step tints one entry.

<figure data-figure="walk"></figure>

Going down one branch before coming back for the next is called depth-first search. Any order gives the same total, so taking the ids first in, first out works too.

### Why it's correct

Nobody is missed. Everyone in the total is linked to the given employee by a chain of reports. When one person on that chain is taken, the next one goes on the stack.

Nobody is counted twice. An id goes on the stack only when its manager is taken, and each employee has at most one manager. Reports never loop, so the given employee can't come up again.

Three near misses give wrong answers:

- **Stopping at the direct reports.** On `chain-five`, five people in a line, this returns 2 instead of 5.
- **Using the id as a position.** The list can be in any order, and ids can skip numbers. On `unsorted-ids` this returns 6 instead of 8.
- **Treating a negative importance as zero.** On `negative-chain` this returns 0 instead of -11.

A recursive walk gives the right totals too, but it makes one nested call for each level. A line of 2,000 employees goes past Python's usual limit of 1,000 nested calls. The stack here is an ordinary list, so it has no such limit.

### Cost

Filling the map takes one pass over the list. After that, each employee is taken at most once, with one lookup each. That is O(n) time. The map holds `n` employees and the stack at most `n` ids, so the space is O(n).
