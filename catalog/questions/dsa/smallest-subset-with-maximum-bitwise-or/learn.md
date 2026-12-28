## Pattern

Dynamic programming over sets of bits: one box for each OR, holding the fewest numbers that make it.

## Key insight

Two groups with the same OR stay equal whatever number joins them next. So for each OR only the smallest group matters, and there are few different ORs.

## Questions that lead there

1. Show `question`. What is the OR of the 6 and the 9? Does the 2 add anything to it?
2. Can taking one more number ever remove a bit? So what is the largest OR of any list?
3. How would you find the smallest group with no cleverness? Show `groups`, then step through it. Why can we stop at step 8?
4. How many numbers can a smallest group have, if every value fits in 10 bits? How many groups is that to try, for 10,000 numbers?
5. The 2 and the 4 together make OR 6. So does the 6 alone. If the 1 joins either group, what happens? Which group would you keep?
6. How many different ORs can there be with 10 bits?
7. So what would you write down for each OR? What is known before any number is added?
8. A new number arrives. What can each group so far do with it?
9. Show `boxes`, then step through it. Before each step, ask which boxes will improve, and to what.
10. Could we just keep every number that brings a new bit? Show `greedy`, then step through it. Which number was a wasted pick?

## Traps

- **Keeping every number that brings a new bit.** Ask: "Could a later number cover two of the ones you kept?" Let them run `greedy-trap`: this gives 3, and the answer is 2.
- **The same idea, largest number first.** Ask whether a large number always covers more. Let them run `typical-spread`: this gives 5, and the answer is 4.
- **Counting the bits of the target.** One number can bring several bits. Let them run `example-1`: the target has 4 bits, and the answer is 2.
- **Sizing the boxes from the length of the list.** Ask which box holds the answer for a list with only a 7. Let them run `single-element`: with length + 1 boxes, Python stops with an index error.
- **Never trying the empty group.** Ask what the largest OR is when every number is 0. Let them run `example-3`: starting at groups of one gives 1, and the answer is 0.

## Prerequisites

- Bitwise OR, and how a number looks in binary.
- Filling a list from earlier entries, as in the fewest coins for an amount.
