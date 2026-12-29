## Pattern

A search over which kind of item goes next, where items of the same kind are counted instead of listed. Each set of counts is solved once and its answer kept (memoization).

## Key insight

Only a group's size modulo the batch size matters. The counts of the groups left also fix how many donuts are gone from the open batch, so those counts alone decide the best answer from there on.

## Questions that lead there

1. Show `question`. Why is the second group not happy?
2. Which group would you serve first, and why? Show `greedy` and step through it. Where does each group's first donut fall?
3. The order 6, 3, 9, 4 makes three groups happy. What do 3 and 9 do together?
4. Show `over` and step through it. For the next group, how does a group of 9 differ from a group of 3?
5. When should a group that fills whole batches be served, and what does it cost the others?
6. Once those are served, what do you have to try, and what question is left after each try?
7. If two orders leave the same groups, can the open batch stand at different places?
8. So what would you store, and under what key?
9. Show `search` and step through it. When does a group add 1? What happens when `1, 0` comes back?

## Traps

- **Serving the largest remainder first.** Ask where the next group starts. Let them run `remainder-trap`.
- **Serving the smallest remainder first.** It splits up groups that fill a batch together. Let them run `mixed-small`.
- **Leaving out the groups that fill whole batches.** Each of them is happy when served first. Let them run `whole-batches`.
- **Testing for a fresh batch after the group instead of before.** The first customer decides. Let them run `two-largest`.
- **A key that holds only the donuts gone from the open batch.** Different groups can be left at the same place in a batch. Let them run `seven-batches`.

## Prerequisites

- The remainder operator, and adding remainders.
- Recursion over a choice, and what ends it.
- Memoization: keeping a function's answers by what decides them.
