## Pattern

Frequency counting: count every item once, then read the items again in order and use the counts to answer.

## Key insight

You can't tell if a string is distinct when you first read it, because a copy may come later. After one full pass its count is final. A second pass over the array then meets the distinct strings in the right order.

## Questions that lead there

1. Show `question`. Which strings get a number, and which one gets number 2?
2. How would you check whether the first string is somewhere else in the array?
3. Do that for every string, in array order. Show `count-again`, then step through it.
4. How many strings does each step read? How many reads is that for 1,000 strings?
5. Two of the strings checked were pear. Did the second read tell us anything new?
6. So what would you like to know about every string before you number any of them?
7. Show `count-then-walk` and step through the first pass. Why can't we give kiwi number 1 as soon as we read it?
8. All the counts are final. Two strings have a count of 1. How do you find which is number 1 and which is number 2? Step through the second pass.
9. What if there are fewer than `k` distinct strings? Show `too-few`, then step through it.

## Traps

- **Numbering the first copy of every string.** Ask whether a string that appears twice should ever get a number. Let them run `repeat-counts-trap`.
- **Sorting the distinct strings.** Ask what order the question counts them in. Let them run `sorted-order-trap`.
- **Choosing during the first pass.** Ask whether a count of 1 can still change. Let them run `repeat-heavy`.
- **Taking item k of a list that is too short.** Ask how many distinct strings there are, and what to return when that is less than k. Let them run `too-few-distinct`.

## Prerequisites

- Hash maps: storing a number under a string and reading it back.
- Going through an array in order and stopping early.
