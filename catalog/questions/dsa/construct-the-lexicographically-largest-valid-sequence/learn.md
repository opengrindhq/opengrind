## Pattern

Backtracking: fill the answer one position at a time, try the best choice first, and take a choice back when it leads nowhere.

## Key insight

Trying the largest number first makes the first complete sequence the largest one, so the search can stop there. A number that fits now can still leave a later position that nothing fills, so the search has to be able to go back.

## Questions that lead there

1. Show `question`. How far apart are the two copies of each number? At which position is the first sequence already larger?
2. How would you find the answer with no cleverness at all? How much of that work is wasted?
3. Which position matters most when you compare two sequences? So which number do you try there first?
4. When does a number k fit at position p? What is different about the 1?
5. Show `stuck`, then step through it. Stop when position 4 comes up and ask which numbers are left, and why neither fits.
6. When nothing fits, which earlier choice should change first?
7. Show `search`, then step through it. Before each step, ask which number goes in next, or which one comes out.
8. Why does taking back the 1 not help? What does taking back the 5 rule out?
9. Why is the first complete sequence the largest, and not just a valid one?

## Traps

- **Never going back.** Ask whether the position after a choice can always be filled. Let them run `six-stuck`.
- **Emptying only one copy.** Ask what is left in the sequence after a number is taken back. Let them run `six-stuck`.
- **Giving the 1 a second copy.** Ask how many positions the 1 takes. Let them run `one`.
- **Trying the smallest number first.** Ask which sequence that finds first, and whether it is the largest. Let them run `eight`.

## Prerequisites

- Recursion, and how to take back a change after a call returns.
- Placing items by position and checking that a second position is empty.
- Comparing sequences from the front, position by position.
