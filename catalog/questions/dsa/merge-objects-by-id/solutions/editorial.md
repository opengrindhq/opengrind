Merging two objects is easy. The hard part is finding which two belong together, because the lists come in any order.

Both approaches read and write the same way. Drop the braces of a string, split it on `", "`, and split each entry on `": "` into a key and a value. To write an object back, put `id` first, then its other keys in alphabetical order.

## Scan the other list for each id

Call two objects with the same id partners. For each object of `first`, read through `second` until its partner turns up. Copy the partner's keys over it, so the values from `second` win. At the end, add the objects of `second` that were never matched, and sort everything by id.

The picture below walks the first example.

<figure data-figure="partner-search"></figure>

It is correct, because every object of `first` is checked against all of `second` until it finds its partner. But an object without a partner costs a read of the whole list. With 100,000 objects in each list and no shared ids, that is 10 billion comparisons.

For `n` and `m` objects it takes `O(n * m + (n + m) log(n + m))` time and `O(n + m)` space.

## Collect by id, then sort

An id appears at most once in each list. So two objects are partners exactly when they carry the same id, and the id itself can say where an object goes.

Keep one row of keys and values for each id. A structure that goes straight from a name, such as an id, to what is stored for it is called a hash map. Here it goes from an id to its row.

1. Give each object of `first` a row.
2. Copy each object of `second` into the row for its id. If there is none, start one.
3. Sort the ids as numbers and write each row out.

Watch id 2 below: its second object goes straight to the right row.

<figure data-figure="shared-rows"></figure>

### Why it is correct

Both objects with one id always reach the same row, and no other object does. Copying keys in never removes one, so the row ends with every key either object had. `second` is copied last, so its value stays on every shared key.

### Traps

**Trusting the order of the lists.** Two sorted lists can be merged by walking them together, one position in each. These lists are not sorted. The picture below runs that walk on ids 5, 1 and 1, 5.

<figure data-figure="unsorted-walk"></figure>

**Sorting ids as text.** The rows can be right and the order still wrong, as on ids 2, 10 and 1.

<figure data-figure="text-order"></figure>

**Treating 0 as missing.** Code such as `new or old` drops a `0` from `second`, because `0` reads as false. If `a` is 5 in `first` and 0 in `second`, the answer is 0.

**Replacing the whole row.** Storing the second object in place of the first loses the keys only the first had. In the third example, `{"id": 7}` in `second` must leave `x` in place.

### Cost

Each object is read once and goes to its row in constant time on average. An object has at most 10 keys, so copying and writing one takes constant time too. Sorting up to `n + m` ids costs the most: `O((n + m) log(n + m))` time in all. The rows take `O(n + m)` space.
