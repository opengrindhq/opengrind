## Pattern

Count, sort the counts, then a greedy walk from the largest count down.

## Key insight

Read any plan's packs from largest to smallest, and each is smaller than the one before. So take the types with the most items first. Each packs the smaller of its own count and the cap, and the cap then drops to one below that pack.

## Questions that lead there

1. Show `question`. How many items are there of each type? Does their order in the list matter?
2. Two types have four items each. Can both pack all four? What is the best those two can do together?
3. How many plans are there if we try every number for every type?
4. If you read a plan's packs from largest to smallest, what do you know about each one and the next?
5. So what single number do we need to remember between one type and the next?
6. Show `small-first`, then step through it. Why does the second type get nothing?
7. Which type should pack first, then?
8. Show `take-down`, then step through it. Which two numbers decide how much a type packs?
9. The number 2 is never used. Could a later type have used it?
10. Why can no other plan have a larger second pack? A larger third one?
11. When can we stop?

## Traps

- **Keeping the cap at the last pack.** Ask whether two types may both pack two. Show the picture same-number, then let them run `equal-counts-trap`.
- **Going by type instead of by count.** Sorting the labels looks tidy, but a small type may come first. Ask what a pack of one leaves for the rest. Let them run `increasing-run`.
- **Going past zero.** Ask what the third type packs when every type has one item. Let them run `all-distinct`.
- **Lowering a count only when it equals the last pack.** Ask what happens to three equal counts: the third is compared with a pack that is already lower. Let them run `example-1`.

## Prerequisites

- Counting how often each value appears, with a hash map.
- Sorting a list of numbers.
