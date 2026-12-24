## Pattern

Hashing with separate chaining. Work out a bucket from the key itself, then search only that bucket.

## Key insight

The same key always gives the same bucket number. So if a key is stored at all, it is in that one bucket, and a call never opens the others.

## Questions that lead there

1. Show `question`. After the second `add(2)`, how many times should 2 be stored?
2. What is the simplest way to keep the keys? What must each method do first? Show `scan`, then step through it.
3. Look at the brace on `contains(2002)`. Why did that call need every key in the list?
4. How many comparisons is that with 6,000 keys stored?
5. The list is slow because a key could be anywhere. What could you work out from the key alone that says where it must be?
6. Say there are 1,000 buckets. Which one does 1002 go to, and which one does 2 go to?
7. They share a bucket. Is that a problem? What must the bucket keep, so that the two are never confused?
8. Show `one-bucket`, one stage at a time. On `contains(2002)`, which keys are compared, and why is it safe to skip the others?
9. What would the second `add(2)` do if it didn't look in the bucket first?
10. Now `remove(1002)`. What must stay, and what should `contains(1002)` say after it? Show `take-out` and check.
11. When would one bucket hold nearly every key, and what does a call cost then?

## Traps

- **Storing a repeat.** Ask how many copies one remove takes out. Let them run `dup-add-remove`.
- **Missing the last key in a bucket.** A search that stops one short never removes it. Let them run `remove-last-in-group`.
- **Treating zero as nothing.** Zero is a real key, not a sign of an empty place. Let them run `zero-key`.
- **Mistaking the bucket for the key.** Keys that share a bucket are still different keys. Let them run `same-group-keys`.

## Prerequisites

- Lists and loops.
- Remainders from division (the modulo operation).
