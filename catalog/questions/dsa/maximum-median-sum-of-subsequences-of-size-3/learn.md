## Pattern

Greedy after sorting: lose the smallest numbers below the medians, then take every second number from the top.

## Key insight

Each median needs its own partner at least as large. So of the 2 largest numbers at most 1 can be a median, of the 4 largest at most 2, and so on. Taking every second number from the top reaches that limit everywhere.

## Questions that lead there

1. Show `question`. Can the largest number, 6, be the median of any group?
2. So what is the best median you can get, and which number must be in its group?
3. The group needs one more number. Which one costs you the least?
4. With those three gone, what is the question about the numbers left? Show `groups`, then step through it.
5. Look at the bottom row at the end. Which of the nine numbers were lost below a median?
6. How much scanning does this take for 99,999 numbers?
7. What could you do once, at the start, so nothing needs a scan?
8. Show `from-the-top`, then step through it. Which positions hold the medians?
9. Of the 4 largest numbers, how many can be medians at most? Of the 6 largest?
10. What if each group were three neighbours instead? Show `near-miss`, then step through it. Which numbers were lost for nothing?

## Traps

- **Three neighbours per group.** Ask: "Which numbers end up lost below the medians?" Let them run `spread-trap`.
- **Adding up the largest of each group.** Ask: "Of 1, 2 and 3, which one is the median?" Let them run `three-trap`.
- **Walking down from the top and not stopping.** Ask: "How many groups are there, so how many numbers should you add?" Let them run `falling`.
- **Skipping the sort.** Ask: "Is the second-to-last number of the input the second-largest?" Let them run `unsorted-mix`.
- **A 32-bit total in C++ or Java.** Ask: "How large can the total get?" Let them run `max-full`.

## Prerequisites

- Sorting a list of numbers.
- The median of three numbers.
- Saying why a greedy choice is safe, at least informally.
