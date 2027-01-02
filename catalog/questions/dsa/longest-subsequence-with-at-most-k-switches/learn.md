## Pattern

Dynamic programming on how a subsequence ends: its last value and the switches it has used.

## Key insight

Every switch costs the same, whatever value it leaves. So a new number either repeats its own value, or switches from the longest subsequence that ends in a different one.

## Questions that lead there

1. Show `question`. If we keep the 9, how many switches does that cost?
2. Someone hands you a subsequence and the next number. What must you know about the subsequence to decide if the number can join?
3. So what would you store for each position? What does "at most" save you from checking later?
4. Show `pairs` at the start. Why does every box begin at the same number?
5. Step through `pairs`. When does an arrow stay in its row, and when does it drop one?
6. Where in the finished grid is the answer, and why not only in the last column?
7. How many pairs of positions is that for 5,000 numbers?
8. Compare the columns of the 4s at the end. Which earlier 4 would a new 4 ever want?
9. Now a switch: three other values end subsequences of different lengths. Which one do you leave from, and why?
10. Show `values`, then step through it. At each step, ask for the repeat and the switch before reading the sentence.
11. What if the longest subsequence in the column already ends in the current value?

## Traps

- **Charging a switch for equal values.** Ask what changes between two 4s side by side. Let them run `example-1`, which then gives 2.
- **Making switches free.** The switch is read from the same column, not one to the left. Let them run `example-1`, which then gives 5.
- **Counting one number twice.** They keep one best length for each limit and update it in place from the lowest limit up. Let them run `equal-run`, which then gives 7 for five numbers.
- **Forgetting the repeat.** They switch whenever another value exists. Let them run `example-1`, which then gives 3.
- **Demanding that every switch is used.** Let them run `exact-trap`, where no subsequence has exactly two.

## Prerequisites

- Hash maps.
- Dynamic programming with one box for each position, such as longest increasing subsequence.
