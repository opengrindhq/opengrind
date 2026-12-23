## Pattern

A running XOR from the front of the array, and a map that counts how many times each value of it has come up.

## Key insight

A subarray's XOR is the running XOR at its end XORed with the running XOR just before its start, because the front they share cancels. So the subarrays that end here and give the target are counted by one question: how many times did the current running XOR, XORed with the target, come up before?

## Questions that lead there

1. Show `question`. Can you find a subarray whose XOR is 4? Is there another?
2. How would you count them all with no cleverness? Show `every-subarray`, then step through it.
3. How many subarrays is that for 50,000 numbers?
4. In that picture, 7 XOR 7 came out as 0. What does any number XORed with itself give?
5. Keep one running XOR from the front of 2, 7, 7, 5. What is it after each number?
6. At the end it is 7, and before the first 7 it was 2. What is the XOR of 7, 7, 5? Show `front-cancels`, then step through it.
7. So if the running XOR now is 7 and the target is 5, what must it have been before a subarray that counts?
8. How could you know how many times that value came up, without looking back? Show `running-xors`, then step through it.
9. Why does the table start with 0 counted once?
10. Which comes first at each number: looking up, or counting the new running XOR? What breaks when the target is 0?

## Traps

- **Remembering only whether a value was seen.** Ask: "If the needed value came up twice, how many subarrays end here?" Let them run `four-ones`.
- **Only counting from the front.** Ask what happens to a subarray that begins later. Let them run `middle-match`.
- **Adding instead of XOR.** Ask what three equal numbers give under each operation. Let them run `triple-equal`.
- **Leaving out the empty start.** Ask what the first number in `example-1` needs to find in the table.
- **Counting the new running XOR before the lookup.** With a target of 0, each number then finds its own value. Let them run `example-2`.

## Prerequisites

- XOR of two numbers, digit by digit in binary.
- Arrays and a single pass over them.
- A hash map from a key to a count.
