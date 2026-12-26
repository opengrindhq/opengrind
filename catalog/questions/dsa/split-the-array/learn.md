## Pattern

Counting. Read the list once, count the copies of each value, and decide from the counts.

## Key insight

A half can hold one copy of a value, and there are two halves. So each value has two slots, and a third copy has nowhere to go. Without a third copy a split always exists. Each value with two copies gives one to each half, and the values with one copy are even in number, so they share out equally.

## Questions that lead there

1. Show `question`. How could you check every split directly? How many are there for 100 values?
2. Which values can get in each other's way inside one half?
3. How many copies of one value can a half hold? So how many slots does each value have?
4. Show `find-a-slot`, then step through it. Before the second 2, ask where it can go.
5. Show `no-slot-left`. Before the last step, ask what happens to the third 6. Why can the code stop there?
6. Say no value has a third copy. Do we know yet that both halves can be the same size?
7. Show `share-out`, then step through it. Why is the number of values with one copy always even?

## Traps

- **Counting the different values.** Ask whether many different values leave room for a third copy. Let them run `triple-of-one`.
- **Refusing any repeat.** Ask whether a second copy could go in the other half. Let them run `one-pair`.
- **Looking for three equal values in a row.** Ask whether the copies must sit side by side. Let them run `heavy-tail`.

## Prerequisites

- Keeping a count for each value in a map.
- Reading a list once with a loop.
