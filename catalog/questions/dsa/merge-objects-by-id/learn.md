## Pattern

Group records by a key, then combine each group. Here the key is the id, the groups have at most two members, and the result is written out in id order.

## Key insight

Keep a hash map from id to that object's keys and values. Put the first list in, then copy each object of the second list into the entry for its id. Writing the second list last makes its values win without any comparing. Then sort the ids as numbers and write each object in the fixed key order.

## Questions that lead there

1. Before any merging, how do you turn one string into an id and a set of keys and values?
2. For one object of the second list, how would you find its partner in the first list? How much work is that for every object?
3. With `10^5` objects in each list, how many comparisons does that search make in the worst case?
4. What would let you go from an id straight to what you have stored for it?
5. When both objects have the same key, which one should you write in last, so the right value is left?
6. Once everything is stored by id, what is left to do before you write the answer?

## Traps

- **First list wins.** The candidate copies the first object over the second. Ask: "On a key both have, whose value is left when you are done?" Run `second-overrides`.
- **Replacing the whole object.** The candidate keeps the second object and drops the first. Ask what happens to a key only the first object has. Run `extra-keys-first`.
- **Skipping a zero.** The candidate falls back to the first value when the second one looks false. Ask what the code does when the second value is zero. Run `overwrite-zero`.
- **Sorting ids as text.** The candidate sorts by the id as it is written. Ask how 10 compares to 2 as words. Run `text-order-ids`.
- **Assuming sorted input.** The candidate walks both lists with one index each. Ask whether the task promises any order. Run `unsorted-input`.

## Prerequisites

- Hash maps: insert, look up, update.
- Sorting numbers, and sorting strings.
- Splitting a string on a fixed separator.
