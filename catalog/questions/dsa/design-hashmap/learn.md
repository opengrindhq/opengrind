## Pattern

A hash map: let the key itself say where its value is kept, so a call looks in one place instead of everywhere.

## Key insight

A search is only needed when the key could be anywhere. If the key's remainder names its bucket, every other bucket can be skipped. If there is a slot for each key, there is nothing left to search.

## Questions that lead there

1. Show `question`. After these calls, which keys are stored, and what should each `get` return?
2. What is the simplest way to keep the pairs and find one? Show `scan`, then step through it.
3. Why must a `put` of a new key read the whole list? How many reads is a missing key among 10,000 pairs?
4. Suppose the pairs were split over 1,000 short lists. How could a key tell you which list it is in, the same way every time?
5. Which list do 7 and 1007 go to? How do you still tell them apart? Show `one-bucket`, then step through it.
6. Why is reading one bucket enough to say a key is missing?
7. What if every key left the same remainder? What does a call cost then?
8. The keys go up to one million. What could you do if you had a place for every one of them?
9. What should a place hold before any call, and why can't that be 0? Show `slots`, then step through it.
10. What does this cost when only three keys are stored? When would you go back to buckets?

## Traps

- **Zero as a value.** A stored 0 is a value, not a missing key. Let them run `overwrite-with-zero`.
- **The largest key.** Ask whether key 1,000,000 has a slot. Let them run `limits-both-ends`.
- **Comparing remainders, not keys.** Two keys in one bucket are still two keys. Let them run `same-bucket-keys`.
- **Adding a second pair.** A second put on a key changes its value. Let them run `overwrite-repeatedly`.
- **Removing what was never stored.** Ask what remove should do then. Let them run `remove-missing-key`.

## Prerequisites

- Arrays and indexing.
- Reading a list from the front to find something.
- The remainder of a division.
- Classes with a constructor and methods.
