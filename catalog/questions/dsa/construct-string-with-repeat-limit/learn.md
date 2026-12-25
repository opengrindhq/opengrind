## Pattern

A greedy choice at each place: write the largest letter allowed there. When a letter is at its limit, the largest other letter goes in between as a break letter.

## Key insight

The first place where two strings differ decides which is larger. So each place should hold the largest letter allowed there, and nothing later can make up for less. A single break letter ends the run, so the largest letter may carry on right after it.

## Questions that lead there

1. Show `question`. Which letter should the string begin with, and how many copies can you write before the limit stops you?
2. Two strings differ first at the second letter. Does anything after that letter matter?
3. The largest letter is at its limit and has copies left. What can go in next? Show `no-return`, then step through it.
4. After that single a, was b allowed again? Show `go-back`, then step through it.
5. Why is a single break letter enough, and why would two be worse?
6. Now two different letters could be the break letter. Which would you use? Show `smallest-between`, then step through it.
7. At which letter was that string beaten? Show `largest-between`, then step through it.
8. This string is shorter than the last one. Why is it still larger?
9. Two a's are left out at the end. Could any string have used them and still been larger?

## Traps

- **Never going back to the largest letter.** Ask whether b is allowed again after the break letter. Let them run `trap-aabbbb`.
- **Using the smallest letter as the break letter.** Ask which letters were allowed at the second place. Let them run `trap-aaabbbccc`.
- **Expecting every letter to be used.** With no other letter left, the copies over the limit stay out. Let them run `all-equal-five-as`.

## Prerequisites

- Counting letters in a list of 26 counters.
- How two strings are compared: the first place where they differ decides.
