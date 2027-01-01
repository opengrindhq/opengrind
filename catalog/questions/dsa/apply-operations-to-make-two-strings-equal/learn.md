## Pattern

Dynamic programming over the differing positions, where each one is either skipped or joined to the one before.

## Key insight

A run of neighbour flips never needs to pass over another difference. So start from `x` for every pair, and only ask which neighbouring gaps to take off that bill.

## Questions that lead there

1. Show `question`. Which positions matter, and which can you ignore?
2. How many positions does one operation flip? So what can happen to the number of differences, and when is the answer -1?
3. Two differences are 5 apart. How could you clear both using only neighbour flips, and what does it cost? When is the other flip better?
4. How would you find the cheapest pairing with no cleverness at all? Show `pairings`, then step through it.
5. Two runs of neighbour flips overlap. What is wasted? Show `overlap`, one stage at a time.
6. So which differences could a run ever join?
7. Suppose every pair starts at `x`. How much does joining a gap take off that total?
8. Two gaps side by side share a difference. Can you use both? What are the two choices for the newest difference?
9. Which earlier answer does each choice build on? Show `refunds`, then step through it.
10. What is left over at the end, and who pays for it?

## Traps

- **Pairing in fixed twos.** Ask: "The two in the middle are next to each other. Who are they paired with?" Let them run `nested-trap`, where fixed twos cost 10 and the answer is 6.
- **Paying the full price for each leftover difference.** Ask how many differences one flip fixes. Let them run `far-pair-trap`, where this returns 6 and the answer is 3.
- **Building a join on the answer just before.** Ask which differences that answer may already have used. Let them run `all-flip-pairs`, where the total goes below zero.
- **Forgetting the odd count.** Let them run `odd-mismatches`. Ask what one operation does to the number of differences.

## Prerequisites

- Walking a string and collecting positions in a list.
- Filling a list where each answer is built from earlier ones.
