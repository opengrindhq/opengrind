## Pattern

A running XOR from the front of the array, taken one bit at a time. For each bit, two notes on the earlier cuts: how many held a 0 or a 1, and what their cut numbers add up to.

## Key insight

A subarray's XOR comes from the two cuts around it. It has a bit exactly when those cuts differ in that bit. So at each end cut, one sum gives the lengths of every subarray that has the bit.

## Questions that lead there

1. Show `question`. What is the XOR of the marked subarray, and what does it add?
2. How would you add them all with no cleverness? Show `every-subarray`, then step through it.
3. How many subarrays do 5,000 values have?
4. What does any value XORed with itself give?
5. A cut holds the XOR of everything before it. How do two cuts give the XOR of the subarray between them? Show `two-cuts` up to the one subarray.
6. When does that XOR have a 1 in the twos bit? Step `two-cuts` to the end.
7. Stand at cut 4 and look at the twos bit. Which earlier cuts matter?
8. If those cuts are 0 and 3, what do the two lengths add up to? Can you get that without visiting each cut?
9. What two notes do you need for each bit? Show `bit-walk`, then step through it.
10. Compare the amounts added at cut 4 with the last column of the first grid. Why do they match?

## Traps

- **Leaving out cut 0.** Ask: "Which cut does a subarray that starts at the first value begin from?" Let them run `example-1`.
- **Too few bits.** Ask how many bits the largest value needs. Let them run `high-bit-trap`.
- **A length that is one short.** Ask how many values lie between cut 0 and cut 1. Let them run `single-seven`.
- **Counting starts but forgetting lengths.** Ask what each start should be multiplied by. Let them run `example-3`.
- **A total that overflows.** In a language with 32-bit integers, ask how large the answer can get. Let them run `full-row`.

## Prerequisites

- XOR of two numbers, and why a number XORed with itself is 0.
- Reading one bit of a number with a shift and an AND.
- Arrays and a single pass over them.
