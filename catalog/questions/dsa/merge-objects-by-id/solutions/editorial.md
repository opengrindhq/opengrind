Both approaches start the same way. Each string is split into its entries on `", "`, and each entry into a key and a value on `": "`. Writing an object back is the reverse: `id` first, then the other keys in sorted order.

## Scan the other list for each id

For each object of the first list, look through the second list for the same id. If you find it, copy its keys in, so its values win, and mark it used. Then add every unused object of the second list, sort all objects by id and write them out.

It is correct, because every pair with a shared id is found and merged, and every other object is kept. But each search can read the whole second list: `O(n * m + (n + m) log(n + m))` time and `O(n + m)` space, for `n` and `m` objects. That is too slow for the largest inputs.

## Collect by id, then sort

Keep a hash map from id to that object's keys and values. Put every object of the first list in. For each object of the second list, copy its keys into the entry for its id, making a new entry if there is none. Its values are written last, so they win on every shared key, whatever they are. Keys only one side has are kept, which gives the union.

Then sort the ids as numbers, not as text, and write each object out. Each object is read and stored once, and the sort dominates: `O((n + m) log(n + m))` time and `O(n + m)` space, with at most 10 keys per object.

On the first example, `first` holds ids 1 and 2, and `second` holds ids 2 and 3:

| Step | Object read | Map after the step |
|---|---|---|
| 1 | first, id 1 | 1: a 5 |
| 2 | first, id 2 | 1: a 5; 2: b 3 |
| 3 | second, id 2 | 1: a 5; 2: b 7, c 1 |
| 4 | second, id 3 | 1: a 5; 2: b 7, c 1; 3: a 4 |

In step 3, `b` changes from 3 to 7 because the second list wins, and `c` is added. Sorting the ids gives 1, 2, 3, so the answer is `{"id": 1, "a": 5}`, `{"id": 2, "b": 7, "c": 1}` and `{"id": 3, "a": 4}`.
