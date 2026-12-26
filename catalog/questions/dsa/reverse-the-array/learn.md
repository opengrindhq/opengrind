## Pattern

Two pointers from opposite ends, where each swap finishes two places.

## Key insight

The first value belongs in the last place, and the last value belongs in the first. Each needs the place the other holds, so one swap finishes both without a second list. The part between them is the same task, two values shorter.

## Questions that lead there

1. Show `question`. Where does the first value end up? Where does the last one?
2. What if you read from left to right and put each value at the front of a new list? Show `insert-front`, then step through it.
3. Look at the orange cells. How many values shift at the last insert? How does that grow with a list of 100,000?
4. In which order could you read the values so that nothing has to shift? Show `copy-back`, then step through it.
5. How much memory does that take? Could you manage without the second list?
6. The last value has to go to the first place. What is there now, and where does that value belong?
7. So what single action finishes both? Show `swap-ends`, then step through it.
8. After one swap, what is left to do? When is nothing left?
9. What happens when the length is odd? Show `odd-middle`, then step through it.
10. What would one more swap do to an even length? Show `one-too-far`, then step through it.

## Traps

- **Swapping once too often.** Ask what a second swap of the same pair does. Let them run `even-length-trap`, then show the picture of one swap too many. An odd length won't catch it, because the middle value only swaps with itself.
- **Sorting instead of reversing.** Ask whether the answer depends on how big the values are, or only on their places. Let them run `unsorted-trap`.
- **Expecting at least one value.** Ask where the two markers start on an empty list, and whether the loop runs. Let them run `empty-list`.

## Prerequisites

- Lists, with places counted from 0.
- Swapping two values.
- Reading a list from its last place to its first.
