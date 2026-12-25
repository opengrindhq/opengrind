## Pattern

Count the different values with a hash set, then cap that count with a limit that comes from the size of the input.

## Key insight

Each candy she eats gives her at most one new type. So she tastes no more types than the bag holds, and no more than half the number of candies. One candy of each type reaches the smaller of the two.

## Questions that lead there

1. Show `question`. How many candies does she eat? So how many types could she taste at the very most?
2. The bag holds four types. Can she taste all four?
3. Now a bag of eight candies with only three types. What stops her this time?
4. Does it matter how many candies of one type there are?
5. So which two numbers decide the answer, and how do they combine?
6. How would you count the types if equal ones sat side by side? Show `count-changes`, then step through it.
7. At the end of that picture, one dot has no type. What does she eat for that candy?
8. Did we need the order, or only which types we have met? What could remember that in one pass?
9. Show `collect-types`, then step through it. Stop before the last step and ask what happens to the last type.
10. What does this pass cost in time, and in space?

## Traps

- **Forgetting the limit of half.** Ask how many candies she eats from a bag of six. Let them run `cap-at-half`.
- **Taking one candy fewer than half.** Ask whether she may eat exactly half. Let them run `two-candies-different`.
- **Counting the changes and leaving out the first type.** Ask how many changes a bag of one type has. Let them run `all-equal`.

## Prerequisites

- Arrays and a single pass over them.
- What a set does with a value it already holds.
- Whole-number division, and taking the smaller of two numbers.
