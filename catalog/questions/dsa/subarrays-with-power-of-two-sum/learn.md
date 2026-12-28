## Pattern

A running total from the front of the list, and a map from each total to the starts that have it before them. Each end then asks one question for each power of 2.

## Key insight

A subarray's sum is the running total after its end minus the running total before its start. So for one end and one power, the total before is known: the current total minus the power. Look it up instead of adding up subarrays.

## Questions that lead there

1. Show `question`. Which subarrays of 1, 2, 1 sum to a power of 2? Does the whole list count?
2. How would you find them all with no cleverness? Show `every-subarray`, then step through it.
3. How can you tell that a number is a power of 2? What does your check say about 0?
4. How many subarrays do 2,000 numbers have? How many sums are you adding up only to throw away?
5. Keep one total from the front of 3, 1, 0, 2. What is it after each number?
6. The total is 6 at the end, and it was 4 before the 0. What do the last two numbers, 0 and 2, sum to?
7. Stay at that end, where the total is 6. For a sum of 2, what must the total before the start be? For a sum of 4?
8. Which powers are worth trying when the total is 6? Why can you stop there?
9. How could you know which starts have that total before them, without looking back? Show `running-totals`, then step through it.
10. Why does the table open with total 0 at start 0?
11. What does a 0 in the list do to the total? Is one start for each total enough? Show `newest-only`, then step through it.
12. In what order do the answers come out? What is left to do before you return them?

## Traps

- **Keeping one start for each total.** Ask: "After a 0, how many starts have the same total before them?" Let them run `zero-gap-trap`, then show the picture that keeps only the newest start, and step through it.
- **Leaving out the total before the first number.** Ask what the subarray in `single-one` needs to find in the table.
- **Counting a sum of 0.** The bit check alone says yes to 0. Let them run `single-zero` with the every-subarray version.
- **Starting the powers at 2.** Ask for the smallest power of 2. Let them run `single-one`.
- **Returning the answers as they were found.** They come out by end, not by start. Let them run `example-2` without the sort.

## Prerequisites

- Arrays and a single pass over them.
- A hash map from a key to a list.
- Powers of 2, and what they look like in binary.
