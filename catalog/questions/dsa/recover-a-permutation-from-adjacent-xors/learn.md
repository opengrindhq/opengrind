## Pattern

XOR away everything you don't want, so that one unknown value is left. Then use it to undo a chain of neighbours.

## Key insight

The XOR of 1 to n is the XOR of the whole hidden list. The encoded values at odd positions cover every value of the list except the first, in pairs. XOR the two results and only the first value is left.

## Questions that lead there

1. Show `question`. If you knew the first value of perm, how would you get the second?
2. What is a value XORed with itself? What is a value XORed with 0?
3. So how many values do we really have to find before the rest follow?
4. With no cleverness, how could you find the first value? Show `every-start`, then step through it. What makes a guess fail?
5. How much work is that for 99,999 values?
6. We know which numbers are in perm, but not their order. Does order matter to XOR? So what can you work out about all of perm?
7. Which two values of perm are inside `encoded[1]`? Which two are inside `encoded[3]`? Which value do those pairs never touch?
8. Show `leftover`, then step through it. Before the last step, ask which column is tinted only once.
9. Show `walk`, then step through it. Why is there never a choice?
10. What would go wrong if n were even?

## Traps

- **Mixing up the shortcut for the XOR of 1 to n.** Show the picture "A wrong total spoils the whole list" and ask what the numbers from 1 to 5 XOR to. Let them run `trap-five-start`: the list starts with 1 instead of 5.
- **Using the even positions of encoded.** Ask which value those pairs leave out. Let them run `example-1`: the list starts with 5, the last value of perm, instead of 4.
- **Forgetting the total.** XORing the odd positions alone gives the first value only when 1 to n XOR to 0. So it passes `example-3` and fails `trap-nine-start`, where the list starts with 8 instead of 9.
- **Stopping the total at n - 1.** Ask which number of perm is then missing from it. Let them run `size-3-reversed`: the first value comes out as 0, which can't be in perm.

## Prerequisites

- Bitwise XOR on small numbers.
- A loop that moves two positions at a time.
