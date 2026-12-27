## Pattern

Top k from a heap with lazy deletion: leave an out-of-date entry where it is, and throw it away when it reaches the front.

## Key insight

An old entry can do harm only at the front of the heap, and one look at the counts exposes it there. So a rating adds a new entry and never searches for the old one. `top` keeps the front entries that agree with the counts, drops the ones that don't, and puts the kept ones back.

## Questions that lead there

1. Show `question`. What should `top()` return here, and why in that order?
2. What is the simplest way to answer correctly? Show `sort-all`, then step through it.
3. What does a rating cost there? What does an answer cost, with thousands of movies and only a few wanted?
4. One rating changes one count. Could we store only the best k movies? Show `old-counts` and step to where the leader is thrown out.
5. What did that short list believe about the leader? Where could it have checked?
6. Say we add a new entry on every rating, best entry in front. What happens to the movie's older entry, and what would it cost to find?
7. When can an old entry spoil an answer? Show `front-check`, then step through it.
8. An old entry of a movie reaches the front. Which entry of the same movie came out before it?
9. Why must the kept entries go back? Show `whole-test`, and look at the last call.
10. One call may throw away many entries. How many can all the calls together throw away?

## Traps

- **Storing k movies with old counts.** The leader looks weak, so it is thrown out. Let them run `stale-heap-trap`.
- **Trusting every entry from the front.** The same movie comes back twice. Let them run `example-4`.
- **Counting looks instead of kept movies.** Removing exactly k entries and then dropping the old ones returns too few. Let them run `example-4`.
- **Not putting the kept entries back.** The first answer is right and the next one is missing movies. Let them run `example-2`.
- **Letting the larger name win a tie.** It happens when the code takes the largest (count, name) pair. Let them run `all-tied-by-name`.
- **Assuming there are always k movies.** The heap can run empty first. Let them run `example-3`.

## Prerequisites

- Counting with a hash map.
- What a heap offers: the best item in front, and O(log n) to add an item or remove the front one.
- Comparing two items by one field, and by a second field on a tie.
