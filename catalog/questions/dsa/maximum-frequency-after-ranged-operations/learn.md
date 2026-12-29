## Pattern

Try only the targets where the count can change, and count each one with binary search on a sorted list.

## Key insight

Draw each number as a bar, from k below it to k above it. A target that isn't in the list can slide left to where a bar starts and lose nothing. So only the numbers themselves and the ends of their bars are worth trying.

## Questions that lead there

1. Show `question`. If the shared value had to be 10, which numbers could get there, and what would each one cost?
2. Some numbers may already equal the target. How do they change the count?
3. So what is the best total for one target, in terms of equal numbers, numbers in reach and operations?
4. Would you try only the numbers in the list? Show `only-listed`, then step through it.
5. Now any integer could be a target. Show `slide-left` at its bars. What does the number of bars over a target tell you?
6. Move to the target between. What is lost if it slides left to where a bar starts? Show the last stage.
7. So which targets are left to try, and how many can there be?
8. Show `scan`, then step through it. At target 7, why is the total 1 when three numbers are in reach?
9. How much work is that for 100,000 numbers? What is each row reading that it doesn't need?
10. If the list were sorted, where would the numbers in reach stand? Show `search`, then step through it.
11. Which two positions give the count, and how do you find them?

## Traps

- **Trying only the numbers in the list.** Ask: "Can two numbers meet at a value neither of them has?" Let them run `gap-target`.
- **Trying only the bar ends.** Then equal numbers never count as free. Let them run `all-equal`.
- **Counting everything in reach.** The operations limit how many can move. Let them run `example-1`.
- **Counting equal numbers twice.** They are in the window too, so subtract them before applying the limit. Let them run `example-3`.
- **Leaving out numbers exactly k away.** The window includes both ends. Let them run `all-ops-fit`.
- **Searching a list that isn't sorted.** The two positions mean nothing then. Let them run `unsorted-mix`.
- **Using 32-bit integers for the window.** Ask how large a target plus k can get. It can reach 3 billion.

## Prerequisites

- Sorting a list, and what it costs.
- Binary search for the first position at or above a value, and the first position above it.
- Sets, to avoid trying a target twice.
