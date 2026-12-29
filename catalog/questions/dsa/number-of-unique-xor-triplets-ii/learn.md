## Pattern

Combine in stages, and keep only the distinct partial results between stages.

## Key insight

The third number sees only the XOR of the first two, not which two they were. There can be over a hundred thousand pairs, but their XOR is always below 2,048. So keep each pair value once, then try every third number on it.

## Questions that lead there

1. Show `question`. Two of the sample triplets give 5. How many times does 5 count?
2. How would you find every result with no cleverness at all? Show `every-triplet`, then step through it.
3. Ten triplets gave only two results. What happens to two equal numbers under XOR?
4. What would go wrong if the three positions had to differ? Show `skipped`, then step through it.
5. How many triplets do 500 numbers make? Is that fast enough to be comfortable?
6. If a number appears twice in the list, can the second copy give a new result?
7. 1 ^ 2 is 3, and 4 ^ 7 is 3. Can any third number tell these two pairs apart?
8. So what do we need to remember about the pairs? Show `same-xor`, then step through it.
9. Where does the third number come in? Show `third-number`, then step through it.
10. Numbers go up to 1,500. What is the largest result XOR can give, and how many pair values can there be?
11. Now count the work: how big is the first table, and how big is the second?

## Traps

- **Making the three positions differ.** Ask whether one position can fill all three places. Let them run `distinct-index-trap`: it gives 1, not 4.
- **Pairing only different numbers.** The pair value 0 goes missing. Ask what pairs a single number has. Let them run `example-3`: it gives 0, not 1. Most longer lists hide this mistake.
- **An array with 1,501 flags.** Ask whether an XOR can be larger than both numbers. Let them run `wide-values`: in most languages the index runs past the end.
- **Assuming every value below the next power of two comes out.** Ask them to list the results of 1, 2 and 4 by hand. Let them run `distinct-index-trap`: that guess gives 8, not 4.

## Prerequisites

- Binary digits, and what XOR does to two of them.
- Sets, which keep one copy of each value.
- Counting the work of nested loops.
