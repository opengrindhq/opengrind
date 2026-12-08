## Pattern

Walking a sorted list once and keeping a value only while it has been kept fewer than the allowed number of times.

## Key insight

In a sorted list, copies of a value sit side by side. A new value is one copy too many only when the two values kept just before it are already equal to it. Looking at those two kept values answers the question each time, so one pass is enough.

## Questions that lead there

1. In a sorted list, where do the copies of one value sit?
2. How many copies of one value may remain, and which copies are kept?
3. When you reach a value, what must you look at among the values you have already kept?
4. If the last two kept values are both 5, what should happen to the next 5?
5. Why does looking at only the last two kept values answer the question every time?

## Traps

- **Keeping only one copy of each value.** Ask how many copies the rule allows. Let them run `dedupe-trap`.
- **Dropping every copy of a frequent value.** Ask whether the rule looks at the whole list or only at a run of equal values. Let them run `frequent-trap`.

## Prerequisites

- Sorted lists, and what sorted means for equal values.
- Building a new list by adding one value at a time.
