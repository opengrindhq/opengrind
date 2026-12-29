## Pattern

Dynamic programming over a position plus one leftover. Name the few facts that describe what remains, and solve each combination once.

## Key insight

A round leaves exactly one of the first three elements. So what remains is always one element left behind and an untouched end of the array. Two numbers describe it, however we got there.

## Questions that lead there

1. Show `question`. What can the first round do, and what does each choice cost?
2. Which first round is the cheapest? Would you always take it? Show `cheap-first`, then step through it.
3. Why did that rule pay for both 7 and 8?
4. If no single choice is safe, what do you have to try? Show `every-round`, then step through it. At each step, what does the round pay, and what does the rest cost?
5. Which boxes come up in more than one branch? What does that suggest?
6. Look at any box in the tree. Which part of it comes from the original array, untouched? What is the other part?
7. So which two numbers are enough to describe a box?
8. Show `boxes` and step through it. Why does the bottom row need no choices? Which three boxes does the purple one read, and what is added to each?
9. Why are those three boxes always final by then?
10. Why does the top row read three rows down, when the others read two?

## Traps

- **Always leaving the largest.** The round is cheap, but the large element is paid for later. Let them run `greedy-trap`.
- **Always leaving the smallest.** Ask whether two large elements could share a round instead. Let them run `leave-the-seven`.
- **Sorting and pairing off the large ones.** A round only sees the first three. Let them run `five-items`.
- **Forgetting that the element left behind can be left again.** Let them run `rising`.
- **Paying the largest of all three.** Only the two removed count. Let them run `equal-pairs`.
- **Stopping with one or two elements left.** They still have to be paid for. Let them run `single-item`.

## Prerequisites

- Recursion that tries each choice and keeps the smallest result.
- Filling a two-dimensional table from entries that are already final.
