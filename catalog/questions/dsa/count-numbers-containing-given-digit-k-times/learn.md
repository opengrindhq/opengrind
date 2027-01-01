## Pattern

Digit DP: choose a number's digits from the left, and store how many ways each kind of start can be finished.

## Key insight

Once two starts of the same length have begun and are below the limit, only the number of copies they hold matters. Starts that hold the same number are finished by exactly the same digits, so count the finishes once and reuse the count.

## Questions that lead there

1. Show `question`. Why does 31 count, but not 25 or 33?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers is that when the range runs from 1 to a billion?
4. Suppose you could count from 1 up to any limit. How would that give you the range? Show `take-off`.
5. Now build a number from its first digit. We want exactly one 3. Which last digits finish a number that starts with 1? With 2? With 3? Show `same-ending`.
6. Starts 1 and 2 are finished by the same digit. What do they have in common?
7. So what is worth storing, and under what key? Show `walk`, then step through it up to start 2.
8. Start 3 is also the first digit of 35. Which last digits may it take? Step on and see.
9. Why do the first two rows get crossed out at the end?
10. How do numbers shorter than the limit fit in? Should a zero in front count as a 0? Show `padded`.
11. How many counts can there be for a limit of 10 digits?

## Traps

- **Counting zeros in front.** Then 97 looks like 097, with one zero. Let them run `example-4`, where the answer doubles from 3 to 6.
- **Not capping the next digit.** Numbers above the limit slip in on both counts. Let them run `example-1`, which comes out as 0.
- **Taking off the count up to low itself.** That drops low when low counts. Let them run `same-digit`, where low is the only number.
- **Sharing a stored count between a capped start and a free one.** They don't have the same digits to choose from. Let them run `typical-range`.
- **Counting at least, not exactly.** Let them run `example-1`, where 33 gets in and the count is 7.

## Prerequisites

- Recursion, and storing answers so they are worked out once.
- Reading a number's digits from the left, as a string.
