## Pattern

One pass that sorts each value into a bucket, then the buckets joined in order. The buckets keep the order values arrive in, and that order is what the statement asks you to keep.

## Key insight

Each value only needs to know which of three kinds it is. If you append each value to its kind's list as you meet it, the order inside each kind is already right. No swapping is needed.

## Questions that lead there

1. Name the kinds a value can be, compared with the pivot. Which kind must come first in the output?
2. Does the statement let you reorder values inside one kind? What must stay the same?
3. If you swap two values to fix the layout, what happens to the values between them?
4. What if you collected each kind in its own list as you walked the array?
5. How would you join those lists so the kinds come out in the right order?

## Traps

- **Swapping values into place.** Ask: "Where does a larger value land after the swap, compared with the other larger values?" Let them run `swap-trap`.
- **Lumping the equal values with the larger ones.** Ask where a copy of the pivot may sit. Let them run `equal-in-middle`.
- **Sorting the whole list.** Ask whether the statement wants the values sorted, or only grouped. Let them run `falling`.

## Prerequisites

- Arrays and a single pass over them.
- Lists you can append to and join.
