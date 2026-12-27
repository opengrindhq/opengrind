## Pattern

A state machine: the state is the place in `s2`, and one whole copy of `s1` is a single move from one place to another.

## Key insight

What a copy of `s1` does depends only on the place in `s2` where it starts. There are at most a hundred places, so work each out once, then take every copy in one lookup.

## Questions that lead there

1. Show `question`. If you knew how many whole copies of `s2` fit in the long string, how would you get the answer?
2. How would you count them by reading one letter at a time? What do you have to remember?
3. When a letter fits, should you ever leave it and wait for a later one?
4. How many letters is that when `s1` has 100 letters and there are a million copies?
5. Could you search one copy alone and multiply? Show `fresh-start`, then step through it. What did the code forget?
6. When a new copy begins, what do you need to know about everything before it?
7. How many different places can a copy start at?
8. What two things should you write down for each of them? Show `one-copy`, then step through it.
9. With those rows in hand, what is left to do for each copy? Show `all-copies`, then step through it.
10. At the end you have a total. What does one group cost?

## Traps

- **Starting again at every copy.** Ask: "You had already taken the a. Where did it go?" Let them run `straddle-trap`.
- **Dividing inside each copy.** Ask what a copy that finishes half a group should add. Let them run `example-1`.
- **Dividing by the wrong count.** The copies of the long string are already counted in the total. Ask what one group is made of. Let them run `example-1`.
- **Leaving a copy as soon as it finishes one whole pattern.** The copy may have letters left that begin the next one. Let them run `example-2`.

## Prerequisites

- Checking whether one string is a subsequence of another with two positions.
- Storing a result for each index in a list.
