## Pattern

Work out every possible answer once, keep the best one for each value in a hash map, then answer each query with one lookup.

## Key insight

A query fixes the value it needs: `first ^ second`. That value is below 2^30, so its shortest substring has at most 30 digits. Reading 30 digits from every start finds them all.

## Questions that lead there

1. Show `question`. Take the first query. Which value `v` makes `v ^ first` equal `second`?
2. If two digits differ, what must `v` have in that column? And if they match? Show `needed-value`, then step through it.
3. Now you know `v`. How would you find its shortest substring with no cleverness at all?
4. How much work is that for 100,000 queries over 10,000 digits? What stays the same from query to query?
5. You know the value of a substring. You read one more digit. How do you get the new value?
6. Two substrings have the same value. Which one is worth keeping? Show `fill-table`, then step through it.
7. Look at the crosses in the grid. Why can no query ever want one of those substrings?
8. How large can `v` be? So how many digits do you have to read from each start?
9. Show `answer-queries`, then step through it. What does it mean when the table has no entry for `v`?

## Traps

- **Keeping the later of two equal lengths.** Ask: "Two substrings are equally short. Which one does the question want?" Let them run `earliest-of-equal-length`.
- **Keeping the first substring found for a value.** An early one may have extra zeros in front. Ask: "Is the first substring worth 11 also the shortest?" Let them run `padded-match`.
- **Skipping every start that holds a 0.** It saves work, but it loses the value zero. Ask: "Which substring is worth 0?" Let them run `zero-target-after-ones`.
- **Stopping one digit too early.** Ask: "How many binary digits does the largest value below 2^30 have?" Let them run `thirty-ones`.

## Prerequisites

- Reading a binary number digit by digit.
- XOR of two numbers.
- A hash map.
