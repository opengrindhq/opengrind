## Pattern

Group items with a hash map, using a key that is the same for every item that belongs together. Here the key is the id, a group has at most two objects, and the groups are written out in id order.

## Key insight

Two objects are partners exactly when their ids match, so the id says where an object goes. Keep one row of keys and values for each id, in a hash map from id to row. Give the first list its rows, then copy each object of the second list into the row for its id. The second list is copied last, so its values stay. Then sort the ids as numbers and write each row out.

## Questions that lead there

1. Show `question`. Which objects of the two lists belong together, and what happens to the others?
2. How do you turn one string into an id and a set of keys and values?
3. How would you find an object's partner with no cleverness at all? Show `partner-search`, then step through it.
4. What did id 1 cost, though it has no partner? With `10^5` objects in each list, how many comparisons is that in all?
5. What do two partners share that no other object has?
6. So where could you store an object, so that its partner finds it with no search?
7. Show `shared-rows`, then step through it. When id 2 comes the second time, which values stay, and why?
8. The rows stand in the order the ids were met. What is left to do before you write the answer?
9. Show `text-order`, then step through it. Why does 10 land before 2?
10. Two sorted lists can be merged by walking them together. Show `unsorted-walk`, then step through it. What goes wrong here?

## Traps

- **First list wins.** The learner copies the first object over the second. Ask: "On a key both have, whose value is left when you are done?" Run `second-overrides`.
- **Replacing the whole row.** The learner stores the second object and drops the first. Ask what happens to a key only the first object has. Run `extra-keys-first`.
- **Skipping a zero.** The learner falls back to the first value when the second one reads as false. Ask what the code does when the second value is 0. Run `overwrite-zero`.
- **Sorting ids as text.** The learner sorts by the id as it is written. Ask how 10 compares to 2 as words. Run `text-order-ids`.
- **Trusting the order of the lists.** The learner walks both lists together, one position in each. Ask whether the task promises any order. Run `unsorted-input`.

## Prerequisites

- Hash maps: insert, look up, update.
- Sorting numbers, and sorting strings.
- Splitting a string on a fixed separator.
