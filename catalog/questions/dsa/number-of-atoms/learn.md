## Pattern

Reading nested groups with a stack. Each open group has its own count table, and a closed group joins the one around it.

## Key insight

A group's number comes after the group. So count one copy in a table of its own, then multiply once, when the group closes.

## Questions that lead there

1. Show `question`. What does the number after a closing bracket multiply?
2. How would you find the counts with no cleverness at all? What if a number is 2 billion?
3. Take `(NaCl)2Na`. When you read the Cl, what don't you know yet?
4. So where can the group's counts wait, without mixing with the counts outside?
5. When the closing bracket and its number arrive, what do you do with them? Show `one-group`, then step through it.
6. Now put a group inside a group. Which of the two closes first?
7. What gives you the most recent open group each time? Show `nested`, then step through it.
8. The inner group joins the outer one, not the whole formula. Why is that enough for the outer number to reach it?
9. At the end, which table holds the answer, and how do you write it out?
10. How do you know where a name ends? Show `short-names`, a wrong version, and step through what it does.

## Traps

- **Ignoring the number after a bracket.** Ask: "How many copies of the group does that 2 mean?" Let them run `group-with-multiplier`.
- **Reading a name as at most two letters.** Ask: "How many small letters can follow the capital?" Let them run `two-long-names`.
- **Listing names in the order they appear.** Ask: "Which sorts first, B or Al?" Let them run `sorted-order-trap`.
- **Expecting a number after every bracket.** Ask: "How many copies is a group with no number?" Let them run `single-bracket-no-count`.
- **Writing a total of 1.** Ask: "What does the output look like when a name appears once?" Let them run `single-letter`.

## Prerequisites

- Stacks: push and pop.
- Counting with a map.
- Reading a number of several digits from a string.
