## Pattern

A running XOR from the front of the list, and a map that counts how many times each value of it has come up.

## Key insight

A move removes two 1s from one bit's column, so a run clears exactly when its XOR is 0. That happens exactly when the running XOR before the run equals the running XOR at its end. So each number asks one question: how many times did this running XOR come up before?

## Questions that lead there

1. Show `question`. Which numbers can take part in a move on bit 0? On bit 1?
2. A move on bit 0 changes one column. What happens to the other columns?
3. When can all the 1s in a column be paired off? Show `pair-off`, then step through it.
4. What does the 1 in the row of 4 need, and can any move give it that?
5. Which single operation tells you, for every bit at once, whether the count of 1s is odd?
6. How would you count the balanced runs with no cleverness? Show `every-run`, then step through it.
7. How many runs is that for 100,000 numbers?
8. Keep one running XOR from the front of 1, 2, 3, 1, 0. What is it after each number?
9. It is 1 after the first number and 1 again at the end. What is the XOR of the numbers between? Show `front-cancels`, then step through it.
10. How could you know how many balanced runs end at a number, without looking back? Show `running-xors`, then step through it.
11. Why does the table start with 0 counted once?

## Traps

- **Leaving out the empty start.** Ask what stands for the point before the first number. Let them run `starts-balanced`.
- **Remembering only whether a value was seen.** Ask: "If this value came up twice before, how many runs end here?" Let them run `two-at-once`.
- **Counting the new value before the lookup.** Each number then matches itself. Let them run `example-1`.
- **Only looking at runs of even length.** Ask whether three numbers can clear each other. Let them run `odd-run`.
- **Checking that the sum is even.** That only looks at bit 0. Ask about 2 on its own, then let them run `starts-balanced`.
- **Counting in 32 bits.** Ask how many runs 100,000 equal numbers can give. Let them run `all-max-large`.

## Prerequisites

- Numbers in binary, and XOR of two numbers bit by bit.
- Arrays and a single pass over them.
- A hash map from a key to a count.
