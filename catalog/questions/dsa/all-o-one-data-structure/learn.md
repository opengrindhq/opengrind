## Pattern

Group the keys by count, and keep the groups in order as the counts change. Then the highest and the lowest are always at the two ends, and a hash map finds any key's group without a search.

## Key insight

A call changes one count by exactly 1. So the key's new group is right next to its old one, or belongs in the gap beside it. The order can be kept with a few link changes, and no sorting.

## Questions that lead there

1. Show `question`. After the first three calls to `inc`, which key is highest, and which is lowest?
2. What is the simplest thing to store, and how would you answer a query from it? Show `scan`, then step through it.
3. At `get_max_key()`, how many counts were read? What if 25,000 keys are stored and 25,000 queries follow?
4. Could you remember only the highest and the lowest key? What happens when `dec` removes the lowest one?
5. When one call changes a key's count, by how much does it move? What happens to the other keys' counts?
6. Put keys with the same count in one bucket, and line the buckets up by count. Where can a key at count 2 go after one `inc`?
7. Show `buckets`, then step through it. At the second `inc("ant")`, why is a new bucket needed?
8. At the second `inc("bee")`, why does bucket 1 have to go?
9. Where do you read the highest key, and the lowest?
10. How do you get from a key to its bucket without looking through them all?
11. At `dec("cat")`, the lowest bucket goes away. How is the new lowest found?
12. To put a bucket in or take one out in the middle, what must each bucket know about its neighbours?

## Traps

- **Keeping a key at count 0.** Ask what the lowest key is after a key is taken off completely. Let them run `zero-count-trap`.
- **Joining the next bucket without checking its count.** Ask which bucket a new key joins when the only bucket is for count 2. Let them run `example-1`.
- **Leaving an empty bucket in the list.** Ask what a query would read from it. Let them run `example-2`.
- **Putting the lower bucket on the wrong side when a count goes down.** Ask which two buckets the new one belongs between. Let them run `example-4`.
- **Nothing stored.** Ask what a query returns on a brand-new counter. Let them run `empty-start-queries`.

## Prerequisites

- Hash maps and sets: finding, adding and removing in one step on average.
- Doubly linked lists: putting a node in or taking one out by changing the links beside it.
