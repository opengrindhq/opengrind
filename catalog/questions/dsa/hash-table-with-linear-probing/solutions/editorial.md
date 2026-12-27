## Walk forward from the starting slot

Every key has a starting slot, but two keys can want the same one. The second key has to go somewhere else, and nothing may be lost.

The starting slot is `key mod m`, the remainder when the key is divided by the number of slots. In the first example there are 4 slots, so 7 starts at slot 3. The key 3 also starts at slot 3. This is called a collision.

The simplest fix is to look at the slots to the right and take the first empty one. The picture below tries that, and stops when it reaches the last slot. Watch what happens to the key 3.

<figure data-figure="stop-at-end"></figure>

The key 3 is lost, and slot 1 is still empty at the end. The room was there. The search just stopped too soon.

### Go round the table

There are as many slots as keys. When a key arrives, the keys before it have filled fewer than `m` slots. So at least one slot is always empty.

A search that looks at every slot must find it. To look at every slot, treat the table as a ring: after the last slot comes slot 0.

For each key:

1. Start at slot `key mod m`.
2. While the slot is taken, move to `(i + 1) mod m`. The remainder turns `m` back into 0, so the last slot leads to the first.
3. Store the key in the empty slot.

The picture below runs this on the same keys, one slot at a time. The grid keeps a row for each key: a cross is a slot that was taken, green is where the key landed. Watch 3 leave the last slot and find slot 0.

<figure data-figure="walk"></figure>

A table that picks a key's place from the key itself is called a hash table. Moving forward one slot at a time after a collision is called linear probing.

### Why it is correct

The walk tries the slots in exactly the order the question gives, and stops at the first empty one. It always stops, because an empty slot exists and one trip round the table visits every slot.

The mark for "empty" needs care. Keys can be 0, so 0 can't mean empty. On `keys = [0, 4, 8, 12]`, the stored 0 would look like a free slot, and 4 would overwrite it. No key is negative, so -1 is safe.

### Cost

If the keys spread out, most of them land after a few tries. The worst case is when they all start at the same slot. The picture below uses the third example, where every key starts at slot 1.

<figure data-figure="crowd"></figure>

Each key passes all the keys stored before it. That is 1 + 2 + 3 + 4 = 10 tries for 4 keys, and about half of n² for n keys. So the time is O(n²) in the worst case. With 1,000 keys that is about 500,000 tries, which is still fast.

The table has one slot for each key, so it takes O(n) space.
