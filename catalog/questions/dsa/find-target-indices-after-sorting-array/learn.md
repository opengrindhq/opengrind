## Pattern

Find a number's position in sorted order by counting, without sorting.

## Key insight

After sorting, every smaller number comes before the copies of the target and every greater number comes after them. So the copies are one block. It starts at the number of smaller numbers and is as long as the number of copies.

## Questions that lead there

1. Show `question`. The 4s are at positions 1, 2 and 5 here. Will they stay there once the list is sorted?
2. What is the most direct way to answer? Show `sorted-walk`, then step through it.
3. Look at the green positions. Why are they always side by side?
4. Which numbers are in front of the first 4? Does the order among them matter?
5. Go back to the list as given. Read a number smaller than 4. What does it do to the block of 4s?
6. What does another 4 do to the block? What does a greater number do? Now show `block`, then step through it.
7. The list is read. What do `below` and `equal` tell you about the block?
8. What is the first position, and when do you stop? Show `write-out`, then step through it.
9. What comes out when the target is not in the list?

## Traps

- **Using the list as given.** Ask where the first 7 goes once the list is sorted. Let them run `shifted-sevens`.
- **Returning only the first position.** Ask how many positions four copies take. Let them run `all-target`.
- **Starting positions at 1.** Ask which position the smallest number takes after sorting. Let them run `smallest-value`.
- **Counting copies as smaller.** They compare with "smaller or equal". Ask whether a 4 comes in front of the first 4. Let them run `example-1`.

## Prerequisites

- Lists and positions that start at 0.
- What sorting does to equal numbers.
- Counting in one pass over a list.
